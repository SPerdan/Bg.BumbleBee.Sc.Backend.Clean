using BG.Feature.PortalFeed.Models;
using BG.Feature.PortalFeed.Services;
using BG.Foundation.Forms.Utils;
using BG.Foundation.Utilities.Utils;
using BG.Project.BGWebsite.PortalFeed.Builders;
using BG.Project.BGWebsite.PortalFeed.Commands;
using BG.Project.BGWebsite.PortalFeed.Models;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using Sitecore.Tasks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;
using Xunit;

namespace BG.Project.BGWebsite.Tests.PortalFeedTests.CommandsTests
{
    public class RunPortalFeedCommandTests : IDisposable
    {
        private Db _db;
        private DbItem _commandItemDb;
        private DbItem _schedulerItemDb;
        private readonly IPortalFeedService _portalFeedService;
        private readonly IPortalFeedBuilder _portalFeedBuilder;
        private readonly IDirectoryManager _directoryManager;

        private readonly DateTime _currentDate = new DateTime(2021, 1, 10, 8, 0, 0);
        private const string StartTime = "07:50";
        private const string EndTime = "08:50";
        private readonly DateTime _lastRun = new DateTime(2021, 1, 9, 8, 0, 0);
        private const string ExpectedPath = "~/attachments";

        public RunPortalFeedCommandTests()
        {
            _db = new Db("web")
            {
                new DbItem("Devices", ItemIDs.DevicesRoot, TemplateIDs.Node)
                {
                    // Adds our device
                    new DbItem("Default", ID.NewID, TemplateIDs.Device)
                    {
                        // Make this device the Default for simplicity
                        { DeviceFieldIDs.Default, "1" }
                    }
                }
            };

            _commandItemDb = new DbItem("CommandItem_", ID.NewID);
            _commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart,
                StartTime);
            _commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd,
                EndTime);
            _db.Add(_commandItemDb);

            _schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);
            _db.Add(_schedulerItemDb);

            // settings
            _db.Configuration.Settings["MediaZipFileName"] = "media.zip";
            _db.Configuration.Settings["XmlFileName"] = "xmlfeed.v4n.xml";
            _db.Configuration.Settings["XmlFeedName"] = "Berkeley Group";
            _db.Configuration.Settings["XmlFeedVersion"] = "4.0n";
            _db.Configuration.Settings["MaximumNumberOfImagesPerDevelopment"] = "20";
            _db.Configuration.Settings["PortalFeedLocalFolderName"] = "attachments";

            // dependencies
            var dateTimeWrapper = Substitute.For<IDateTimeWrapper>();
            _portalFeedService = Substitute.For<IPortalFeedService>();
            _portalFeedBuilder = Substitute.For<IPortalFeedBuilder>();
            _directoryManager = Substitute.For<IDirectoryManager>();
            dateTimeWrapper.GetCurrentDateTime().Returns(_currentDate);

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<IPortalFeedService>().Returns(_portalFeedService);
            dependencyResolver.GetService<IPortalFeedBuilder>().Returns(_portalFeedBuilder);
            dependencyResolver.GetService<IDirectoryManager>().Returns(_directoryManager);
            dependencyResolver.GetService<IDateTimeWrapper>().Returns(dateTimeWrapper);
            DependencyResolver.SetResolver(dependencyResolver);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db?.Dispose();
            SiteContextFactory.Reset();
        }

        [Fact]
        public void RunPortalFeedCommand_IsNotWebDb_NotExecuting()
        {
            _db = new Db("master");
            _commandItemDb = new DbItem("CommandItem_", ID.NewID);
            _schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);

            _db.Add(_commandItemDb);
            _db.Add(_schedulerItemDb);

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite", "master");
            using (new SiteContextSwitcher(siteContext))
            {
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(_commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);
                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(_schedulerItemDb.ID));

                var portalFeedCommand = new RunPortalFeedCommand();

                // Act
                portalFeedCommand.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                _portalFeedService.DidNotReceive().CreateMediaZipFile(Arg.Any<IList<PortalFeedMedia>>(), Arg.Any<Database>(), Arg.Any<string>());
            }
        }

        [Fact]
        public void RunPortalFeedCommand_WrongTimeFrameFormat_ReturnsEmpty()
        {
            //Arrange
            _commandItemDb = new DbItem("CommandItem", ID.NewID);
            _commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart, "2:15");
            _commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd, "14:7");
            _db.Add(_commandItemDb);
            
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(_commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(_schedulerItemDb.ID));
                schedulerItem.LastRun.Returns(DateTime.Now.AddMinutes(-5));
                schedulerItem.Database.Returns(_db.Database);
                var portalFeedCommand = new RunPortalFeedCommand();

                // Act
                portalFeedCommand.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                _portalFeedService.DidNotReceive().CreateMediaZipFile(Arg.Any<IList<PortalFeedMedia>>(), Arg.Any<Database>(), Arg.Any<string>());
            }
        }

        [Fact]
        public void RunPortalFeedCommand_IsNotDue_ReturnsEmpty()
        {
            //Arrange
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(_commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(_schedulerItemDb.ID));
                schedulerItem.LastRun.Returns(_currentDate.AddMinutes(-10));
                schedulerItem.Database.Returns(_db.Database);
                var portalFeedCommand = new RunPortalFeedCommand();

                // Act
                portalFeedCommand.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                _portalFeedService.DidNotReceive().CreateMediaZipFile(Arg.Any<IList<PortalFeedMedia>>(), Arg.Any<Database>(), Arg.Any<string>());
            }
        }

        [Fact]
        public void RunPortalFeedCommand_IsDue()
        {
            //Arrange
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(_commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(_schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);
                schedulerItem.LastRun.Returns(_lastRun);

                var mediaItems = new List<PortalFeedMedia>()
                {
                    new PortalFeedMedia()
                };
                var portalFeedSource = new PortalFeedSource();
                _portalFeedBuilder.GenerateFeed(Arg.Any<PortalFeedBuilderSettings>(), ref mediaItems)
                    .Returns(portalFeedSource);

                var directoryInfo = new DirectoryInfo(ExpectedPath);
                _directoryManager.Create(ExpectedPath).ReturnsForAnyArgs(directoryInfo);

                // Act
                var portalFeedCommand = new RunPortalFeedCommand();
                portalFeedCommand.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                _portalFeedService.DidNotReceiveWithAnyArgs().CreateMediaZipFile(default, default, default);
            }
        }

        private static FakeSiteContext SetFakeContext(string culture, string extraRootPath = "", string database = "web")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["culture"] = culture,
                ["database"] = database,
                ["name"] = "BKWebsite"
            });
        }
    }
}
