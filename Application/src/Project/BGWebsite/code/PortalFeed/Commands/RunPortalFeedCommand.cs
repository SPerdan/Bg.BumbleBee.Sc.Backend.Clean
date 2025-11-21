using BG.Feature.PortalFeed.Models;
using BG.Feature.PortalFeed.Services;
using BG.Foundation.Forms.Utils;
using BG.Foundation.Utilities.Extensions;
using BG.Foundation.Utilities.Utils;
using BG.Project.BGWebsite.PortalFeed.Builders;
using BG.Project.BGWebsite.PortalFeed.Models;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.IO;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Xml.Serialization;

namespace BG.Project.BGWebsite.PortalFeed.Commands
{
    public class RunPortalFeedCommand
    {
        private static readonly string MediaZipFileName = Settings.GetSetting(Feature.PortalFeed.Constants.SettingsItems.MediaZipFileName);
        private static readonly string XmlFileName = Settings.GetSetting(Feature.PortalFeed.Constants.SettingsItems.XmlFileName);
        private static readonly string XmlFeedName = Settings.GetSetting(Feature.PortalFeed.Constants.SettingsItems.XmlFeedName);
        private static readonly string XmlFileVersion = Settings.GetSetting(Feature.PortalFeed.Constants.SettingsItems.XmlFeedVersion);
        private static readonly string PortalFeedLocalFolderName = Settings.GetSetting(Feature.PortalFeed.Constants.SettingsItems.PortalFeedLocalFolderName);
        private static readonly string MaximumNumberOfImagesPerDevelopment = Settings.GetSetting(Feature.PortalFeed.Constants.SettingsItems.MaximumNumberOfImagesPerDevelopment);

        private static string PortalFeedLocalFolder { get; } = FileUtil.MapPath(PortalFeedLocalFolderName);
        private static string MediaZipFileFullPath { get; } = FileUtil.MakePath(PortalFeedLocalFolder, MediaZipFileName);
        private static string _dateFormat = "yyyy-MM-dd:HH:mm";

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter",
            Justification = "This is the required structure for Scheduler Jobs, but in this case we don't need the parameters.")]
        public void Execute(Item[] items, Sitecore.Tasks.CommandItem command, Sitecore.Tasks.ScheduleItem schedule)
        {
            if (command.Database.Name != Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Web)
            {
                return;
            }

            Log.Info($"Portal Feed - after database check. UTC {_dateFormat} {DateTime.UtcNow.ToString(_dateFormat)}", this);

            var _dateTimeWrapper = DependencyResolver.Current.GetService<IDateTimeWrapper>();

            var timeFrameStart = DatetimeHelper.ParseTimeFrame(command.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart]);
            var timeFrameEnd = DatetimeHelper.ParseTimeFrame(command.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd]);           

            if (timeFrameStart == null || timeFrameEnd == null ||
                !DatetimeHelper.SchedulerIsDue(schedule, timeFrameStart.Value, timeFrameEnd.Value, _dateTimeWrapper.GetCurrentDateTime())) return;

            Log.Info($"Portal Feed - after scheduling check. UTC {_dateFormat} {DateTime.UtcNow.ToString(_dateFormat)}", this);

            using (new SiteContextSwitcher(GetSiteContext(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName, command.Database)))
            {
                var device = command.Database.Resources.Devices.GetAll().FirstOrDefault(t =>
                    t.Name.Equals(Constants.PortalFeedData.DefaultDevice, StringComparison.OrdinalIgnoreCase));
                if (device != null)
                {
                    Sitecore.Context.Data.Device = device;
                }

                try
                {
                    var _portalFeedService = DependencyResolver.Current.GetService<IPortalFeedService>();

                    var filePath = CreateXmlFeed(out var mediaItems);

                    var zipCreated = _portalFeedService.CreateMediaZipFile(mediaItems, command.Database, MediaZipFileFullPath);
                    var filesToUpload = new List<FileToUpload>
                    {
                        new FileToUpload()
                        {
                            LocalFilePath = filePath,
                            FileName = XmlFileName
                        }
                    };
                    if (zipCreated)
                    {
                        filesToUpload.Add(new FileToUpload
                        {
                            LocalFilePath = MediaZipFileFullPath,
                            FileName = MediaZipFileName
                        });
                    }

                    _portalFeedService.UploadFiles(filesToUpload);
                }
                catch (Exception e)
                {
                    Log.Error("Portal Feed - An Error occured while trying to run Portal Feed.", e, this);
                }
            }
        }

        private string CreateXmlFeed(out List<PortalFeedMedia> mediaItems)
        {
            var _directoryManager = DependencyResolver.Current.GetService<IDirectoryManager>();
            mediaItems = new List<PortalFeedMedia>();

            var portalFeedBuilder = DependencyResolver.Current.GetService<IPortalFeedBuilder>();
            var portalFeedProcessorSettings = new PortalFeedBuilderSettings()
            {
                FileName = XmlFileName,
                FeedName = XmlFeedName,
                FeedVersion = XmlFileVersion,
                FilterByStatus = Feature.Developments.Constants.DevelopmentsListStatus.AvailableForPortalFeed
            };
            int.TryParse(MaximumNumberOfImagesPerDevelopment, out var maximumNumberOfImagesPerDevelopment);
            portalFeedProcessorSettings.MaximumNumberOfImagesPerDevelopment = maximumNumberOfImagesPerDevelopment;

            Log.Info("Portal Feed - Start generating serializable feed object.", this);
            var xmlFeed = portalFeedBuilder.GenerateFeed(portalFeedProcessorSettings, ref mediaItems);
            Log.Info("Portal Feed - Finished generating serializable feed object.", this);

            _directoryManager.Create(PortalFeedLocalFolder);

            var fullPath = FileUtil.MakePath(PortalFeedLocalFolder, XmlFileName);
            TextWriter writer = null;

            try
            {
                var serializer = new XmlSerializer(typeof(PortalFeedSource));
                writer = new StreamWriter(fullPath);
                serializer.Serialize(writer, xmlFeed);
            }
            catch (Exception ex)
            {
                Log.Error("Portal Feed - An Error occured trying to serialize data.", ex, this);
                throw;
            }
            finally
            {
                writer?.Dispose();
            }

            return fullPath;
        }
                
        private SiteContext GetSiteContext(string siteName, Database database)
        {
            var site = Factory.GetSite(siteName);
            site.Database = database;
            return site;
        }
    }
}