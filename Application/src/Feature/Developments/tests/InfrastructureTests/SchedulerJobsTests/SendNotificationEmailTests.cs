using BG.Feature.Developments.Infrastructure.SchedulerJobs;
using BG.Feature.Developments.Models.MailNotification;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Feature.Developments.Tests.Models.MailNotification;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.MailNotifications.Models;
using BG.Foundation.Utilities.Utils;
using HtmlAgilityPack;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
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
using System.Linq;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.SchedulerJobsTests
{
    public class SendNotificationEmailTests : IDisposable
    {
        private Db _db;
        private readonly IDevelopmentsNotificationsService _notificationService;
        private readonly IDevelopmentsService _developmentsService;
        private readonly ISendNotificationEmailService _sendNotificationEmailService;
        private readonly IDateTimeWrapper _dateTimeWrapper;

        private const string NotificationEmailTemplate = "Resources/send_alerts.html";

        private readonly DateTime _currentDate = new DateTime(2021, 1, 10, 8, 0, 0, DateTimeKind.Local);
        private const string StartTime = "07:50";
        private const string EndTime = "08:50";
        private readonly DateTime _lastRun = new DateTime(2021, 1, 9, 8, 0, 0, DateTimeKind.Local);
        private readonly string SavedSearchResultsEmail = "utm_source=internaldatabase&utm_medium=email&utm_campaign=019062_mhmhpnotifications&utm_content=";
        private readonly string SavedSearchEmailSubjectLine = "Your Development and Property alert from berkeleygroup.co.uk";

        public SendNotificationEmailTests()
        {
            _db = new Db("web");
            _notificationService = Substitute.For<IDevelopmentsNotificationsService>();
            _developmentsService = Substitute.For<IDevelopmentsService>();
            _sendNotificationEmailService = new SendNotificationEmailService(_notificationService, _developmentsService);// Substitute.For<ISendNotificationEmailService>();
            _dateTimeWrapper = Substitute.For<IDateTimeWrapper>();
            _dateTimeWrapper.GetCurrentDateTime().Returns(_currentDate);

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<IDevelopmentsNotificationsService>().Returns(_notificationService);
            dependencyResolver.GetService<IDevelopmentsService>().Returns(_developmentsService);
            dependencyResolver.GetService<IDateTimeWrapper>().Returns(_dateTimeWrapper);
            dependencyResolver.GetService<ISendNotificationEmailService>().Returns(_sendNotificationEmailService);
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
        public void SendNotificationEmail_WrongTimeFrameFormat_ReturnsEmpty()
        {
            //Arrange
            var commandItemDb = new DbItem("CommandItem", ID.NewID);
            commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart, "2:15");
            commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd, "14:7");
            _db.Add(commandItemDb);

            var schedulerItemDb = new DbItem("SchedulerItem", ID.NewID);
            _db.Add(schedulerItemDb);

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.LastRun.Returns(DateTime.Now.AddMinutes(-5));
                schedulerItem.Database.Returns(_db.Database);
                var notificationEmail = new SendNotificationEmail();

                // Act
                notificationEmail.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                _notificationService.DidNotReceive().GetNotificationEmailMessageData(_db.Database);
            }
        }

        [Fact]
        public void SendNotificationEmail_IsNotDue_ReturnsEmpty()
        {
            //Arrange
            var commandItemDb = new DbItem("CommandItem", ID.NewID);
            commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart, StartTime);
            commandItemDb.Fields.Add(Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd, EndTime);
            _db.Add(commandItemDb);

            var schedulerItemDb = new DbItem("SchedulerItem", ID.NewID);
            _db.Add(schedulerItemDb);

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.LastRun.Returns(_currentDate.AddMinutes(-10));
                schedulerItem.Database.Returns(_db.Database);
                var notificationEmail = new SendNotificationEmail();

                // Act
                notificationEmail.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                // Assert
                _notificationService.DidNotReceive().GetNotificationEmailMessageData(_db.Database);
            }
        }

        [Fact]
        public void SendNotificationEmail_IsDue_ReturnsNoData()
        {
            //Arrange
            var commandItemDb = new DbItem("CommandItem_", ID.NewID);

            commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart,
                StartTime);
            commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd,
                EndTime);
            _db.Add(commandItemDb);

            var schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);
            _db.Add(schedulerItemDb);

            _notificationService.GetMailNotificationModels().Returns(new List<MailNotificationModel>());
            _notificationService.GetNotificationEmailMessageData(Arg.Any<Database>()).Returns(new EmailMessage());

            //Act
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);
                schedulerItem.LastRun.Returns(_lastRun);

                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage);

                var notificationEmail = new SendNotificationEmail();

                // Act
                notificationEmail.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                //Assert
                _notificationService.Received(1).GetNotificationEmailMessageData(Arg.Any<Database>());
                _notificationService.Received(1).GetMailNotificationModels();
            }
        }

        [Fact]
        public void SendNotificationEmail_IsDue_ReturnsNoNewDevelopments()
        {
            //Arrange
            var commandItemDb = new DbItem("CommandItem_", ID.NewID);
            commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart,
                StartTime);
            commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd,
                EndTime);
            _db.Add(commandItemDb);

            var schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);
            _db.Add(schedulerItemDb);

            _notificationService.GetNotificationEmailMessageData(Arg.Any<Database>()).Returns(new EmailMessage()); //Act
            _notificationService.GetMailNotificationModels().Returns(new List<MailNotificationModel>()
            {
                new MailNotificationModel()
                {
                    Email = "test@endava.com",
                    Items = new List<DevelopmentMailNotification>(),
                    SearchId = new Guid("300009AE-3460-43E5-B37A-716232D7202B")
                }
            });

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);
                schedulerItem.LastRun.Returns(_lastRun);

                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage);

                //Act
                var notificationEmail = new SendNotificationEmail();
                notificationEmail.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                //Assert
                _notificationService.Received(1).GetNotificationEmailMessageData(Arg.Any<Database>());
                _notificationService.Received(1).GetMailNotificationModels();
                _notificationService.Received(1).UpdateDateSendNotification(new Guid("300009AE-3460-43E5-B37A-716232D7202B"), Arg.Any<DateTime>());
                _notificationService.DidNotReceive().SendNotificationEmail(Arg.Any<EmailMessage>(), Arg.Any<bool>(), addHeader: true);
            }
        }

        [Fact]
        public void SendNotificationEmail_IsDue_ThrowsException()
        {
            //Arrange
            var commandItemDb = new DbItem("CommandItem_", ID.NewID);
            commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart,
                StartTime);
            commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd,
                EndTime);
            _db.Add(commandItemDb);

            var schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);
            _db.Add(schedulerItemDb);

            _notificationService.GetMailNotificationModels().Throws(new Exception());

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);
                schedulerItem.LastRun.Returns(_lastRun);

                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage);

                //Act
                var notificationEmail = new SendNotificationEmail();
                notificationEmail.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                //Assert
                _notificationService.DidNotReceive().UpdateDateSendNotification(Arg.Any<Guid>(), Arg.Any<DateTime>());
                _notificationService.DidNotReceive().SendNotificationEmail(Arg.Any<EmailMessage>(), Arg.Any<bool>(), addHeader: true);
            }
        }

        [Fact]
        public void SendNotificationEmail_IsDue_ReturnsDataAndEmailSent()
        {
            //Arrange
            var commandItemDb = new DbItem("CommandItem_", ID.NewID);
            commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart,
                StartTime);
            commandItemDb.Fields.Add(
                Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd,
                EndTime);
            _db.Add(commandItemDb);

            var schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);
            _db.Add(schedulerItemDb);

            var emailMessage = new EmailMessage { BodyRichText = HtmlContent(), Subject = SavedSearchEmailSubjectLine };

            var notificationModels = SetNotificationData().ToList();
            _notificationService.GetMailNotificationModels().Returns(notificationModels);
            _notificationService.GetNotificationEmailMessageData(Arg.Any<Database>()).Returns(emailMessage);
            _notificationService.GetFullResultsUrl(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(),
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns(string.Empty);
            _notificationService.GetImageData(Arg.Any<Item>(), Arg.Any<ID>()).Returns(new Image()
            {
                Path = string.Empty,
                Alt = string.Empty
            });
            _notificationService.GetDevelopmentUrl(Arg.Any<ID>()).Returns(string.Empty);
            _notificationService.GetPropertyUrl(Arg.Any<PropertyItem>(), Arg.Any<Item>()).Returns(string.Empty);
            _notificationService.SendNotificationEmail(Arg.Any<EmailMessage>(), Arg.Any<bool>(), addHeader: true).Returns(true);
            _developmentsService.GetMarketingTrackingData(Arg.Any<ID>()).Returns(SavedSearchResultsEmail + SavedSearchEmailSubjectLine);

            //Act
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);

                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));
                schedulerItem.Database.Returns(_db.Database);
                schedulerItem.LastRun.Returns(_lastRun);

                DevelopmentsHelper.SetSearchReferencedItems(_db, Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage);

                var notificationEmail = new SendNotificationEmail();
                notificationEmail.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                //Assert
                var contentToSend = emailMessage.BodyRichText;
                var parsedData = GetHtmlParsedData(contentToSend);
                var emailTemplate = new EmailMessage()
                {
                    BodyRichText = contentToSend,
                    To = notificationModels.First().Email
                };
                Assert.Equal(notificationModels.First().SearchLocation, parsedData.SearchTerm);
                Assert.Equal(notificationModels.First().Items.Count().ToString(), parsedData.DevelopmentsColumns);
                Assert.Equal(notificationModels.First().Items.Where(x => x.Properties != null).SelectMany(x => x.Properties).Count().ToString(), parsedData.PropertiesRows);
                _notificationService.Received(1).SendNotificationEmail(Arg.Is<EmailMessage>(a => a.BodyRichText.Equals(emailTemplate.BodyRichText) && a.To.Equals(emailTemplate.To)), true, addHeader: true);
                _notificationService.Received(1).UpdateDateSendNotification(notificationModels.First().SearchId, Arg.Any<DateTime>());
            }
        }

        [Fact]
        public void SendNotificationEmail_IsNotWebDb_NotExecuting()
        {
            _db = new Db("master");
            var commandItemDb = new DbItem("CommandItem_", ID.NewID);
            var schedulerItemDb = new DbItem("SchedulerItem_", ID.NewID);

            _db.Add(commandItemDb);
            _db.Add(schedulerItemDb);

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite", "master");
            using (new SiteContextSwitcher(siteContext))
            {
                var commandItem = Substitute.For<CommandItem>(_db.GetItem(commandItemDb.ID));
                commandItem.Database.Returns(_db.Database);
                var schedulerItem = Substitute.For<ScheduleItem>(_db.GetItem(schedulerItemDb.ID));

                var notificationEmail = new SendNotificationEmail();

                notificationEmail.Execute(new List<Item>().ToArray(), commandItem, schedulerItem);

                _notificationService.DidNotReceiveWithAnyArgs().GetNotificationEmailMessageData(_db.Database);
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

        private IEnumerable<MailNotificationModel> SetNotificationData()
        {
            var development1 = new DbItem("Dev Page 1", ID.NewID)
            {
                new DbField("Page Title", Templates.Pages.DevelopmentPage.Fields.PageTitle)
                {
                    Value = "Dev Page 1"
                }
            };
            _db.Add(development1);

            var development2 = new DbItem("Dev Page 2", ID.NewID)
            {
                new DbField("Page Title", Templates.Pages.DevelopmentPage.Fields.PageTitle)
                {
                    Value = "Dev Page 2"
                }
            };

            _db.Add(development2);

            var development3 = new DbItem("Dev Page 3", ID.NewID)
            {
                new DbField("Page Title", Templates.Pages.DevelopmentPage.Fields.PageTitle)
                {
                    Value = "Dev Page 3"
                }
            };
            _db.Add(development3);

            var development4 = new DbItem("Dev Page 4", ID.NewID)
            {
                new DbField("Page Title", Templates.Pages.DevelopmentPage.Fields.PageTitle)
                {
                    Value = "Dev Page 4"
                }
            };
            _db.Add(development4);

            var properties1 = new List<PropertyItem>();
            var properties2 = new List<PropertyItem> {
                new PropertyItem()
                {
                    PropertyId = new ID("e8338a26-f6c1-ea11-a812-000d3a7ed566"),
                    PropertyNumber = "prop1 1",
                    PropertyShowPrice = "true",
                    PropertyNoOfBathrooms = "2",
                    PropertySiteCode = "H550",
                    PropertyPlotCode = "0511",
                    PropertyPrice = 50000
                },
                new PropertyItem()
                {
                    PropertyId = new ID("14fa9459-e9b5-ea11-a812-000d3a7ed677"),
                    PropertyNumber = "prop1 2",
                    PropertyShowPrice = "true",
                    PropertyNoOfBathrooms = "3",
                    PropertySiteCode = "H551",
                    PropertyPlotCode = "0512",
                    PropertyPrice = 50000
                },
                new PropertyItem()
                {
                    PropertyId = new ID("14fa9459-e9b5-ea11-a812-000d3a7ed678"),
                    PropertyNumber = "prop1 3",
                    PropertyShowPrice = "true",
                    PropertyNoOfBathrooms = "1",
                    PropertySiteCode = "H551",
                    PropertyPlotCode = "0512",
                    PropertyPrice = 50000
                },
                new PropertyItem()
                {
                    PropertyId = new ID("14fa9459-e9b5-ea11-a812-000d3a7ed699"),
                    PropertyNumber = "prop1 4",
                    PropertyShowPrice = "true",
                    PropertyNoOfBathrooms = "1",
                    PropertySiteCode = "H551",
                    PropertyPlotCode = "0512",
                    PropertyPrice = 50000
                }
            };

            var properties3 = new List<PropertyItem> {
                new PropertyItem()
                {
                    PropertyId = new ID("14fa9459-e9b5-ea11-a812-000d3a7ed667"),
                    PropertyNumber = "prop3",
                    PropertyShowPrice = "true",
                    PropertyNoOfBathrooms = "3",
                    PropertySiteCode = "H551",
                    PropertyPlotCode = "0555",
                    PropertyPrice = 50000
                }
            };

            var properties4 = new List<PropertyItem>
            {
                new PropertyItem()
                {
                    PropertyId = new ID("14fa9459-e9b5-ea11-a812-000d3a7ed627"),
                    PropertyNumber = "prop4 1",
                    PropertyShowPrice = "true",
                    PropertyNoOfBathrooms = "3",
                    PropertySiteCode = "H551",
                    PropertyPlotCode = "0512",
                    PropertyPrice = 50000
                },
                new PropertyItem()
                {
                    PropertyId = new ID("14fa9459-e9b5-ea11-a812-000d3a7ed652"),
                    PropertyNumber = "prop4 2",
                    PropertyShowPrice = "true",
                    PropertyNoOfBathrooms = "3",
                    PropertySiteCode = "H551",
                    PropertyPlotCode = "0512",
                    PropertyPrice = 50000
                },
                new PropertyItem()
                {
                    PropertyId = new ID("14fa9459-e9b5-ea11-a812-000d3a7ed617"),
                    PropertyNumber = "prop4 3",
                    PropertyShowPrice = "true",
                    PropertyNoOfBathrooms = "3",
                    PropertySiteCode = "H551",
                    PropertyPlotCode = "0512",
                    PropertyPrice = 50000
                }
            };

            var items = new List<DevelopmentMailNotification>
            {
                new DevelopmentMailNotification {DevelopmentPage = _db.GetItem(development1.ID), Properties = properties1},
                new DevelopmentMailNotification {DevelopmentPage = _db.GetItem(development2.ID), Properties = properties2},
                new DevelopmentMailNotification {DevelopmentPage = _db.GetItem(development3.ID), Properties = properties3},
                new DevelopmentMailNotification {DevelopmentPage = _db.GetItem(development4.ID), Properties = properties4}
            };

            return new List<MailNotificationModel>
            {
                new MailNotificationModel
                {
                    Email = "test@gmail.com",
                    Items = items,
                    SearchLocation = "london",
                    SearchBedrooms = "",
                    SearchId = new Guid("300009AE-3460-43E5-B37A-716232D7201B"),
                    SearchPrice = string.Empty,
                    SearchPropertyType = string.Empty
                }
            };
        }

        private static string HtmlContent()
        {
            return File.ReadAllText(NotificationEmailTemplate);
        }

        private static ParsedHtmlModel GetHtmlParsedData(string content)
        {
            var document = new HtmlDocument();
            document.LoadHtml(content);

            var searchTerm = document.DocumentNode.SelectNodes("//span[contains(@style,'color: #d2001a;')]")[0];
            var devColumns = document.DocumentNode.SelectNodes($"//th[contains(@class, '{Constants.EmailNotification.DevColumnClass}')]").Count;
            var propRows = document.DocumentNode.SelectNodes($"//tr[(@class='{Constants.EmailNotification.PropRowClass}')]").Count;

            return new ParsedHtmlModel
            {
                SearchTerm = searchTerm.InnerText.Trim(),
                DevelopmentsColumns = devColumns.ToString(),
                PropertiesRows = propRows.ToString()
            };
        }
    }
}