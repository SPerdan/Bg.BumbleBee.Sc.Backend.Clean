using BG.Feature.Developments.Services;
using BG.Foundation.Utilities.Extensions;
using BG.Foundation.Utilities.Utils;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Tasks;
using System;
using System.Web.Mvc;
using DateTime = System.DateTime;

namespace BG.Feature.Developments.Infrastructure.SchedulerJobs
{
    public class SendNotificationEmail
    {
        private ISendNotificationEmailService _sendNotificationEmailService;
        private IDateTimeWrapper _dateTimeWrapper;

        public void Execute(Item[] items, CommandItem commandItem, ScheduleItem scheduleItem)
        {
            if (commandItem.Database.Name != Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Web)
            {
                return;
            }

            _dateTimeWrapper = DependencyResolver.Current.GetService<IDateTimeWrapper>();

            var timeFrameStart = DatetimeHelper.ParseTimeFrame(commandItem.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart]);
            var timeFrameEnd = DatetimeHelper.ParseTimeFrame(commandItem.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd]);

            if (timeFrameStart == null || timeFrameEnd == null || !DatetimeHelper.SchedulerIsDue(scheduleItem, timeFrameStart.Value, timeFrameEnd.Value, _dateTimeWrapper.GetCurrentDateTime()))
            {
                return;
            }

            Log.Info("Notification Email Scheduler Started Run at " + DateTime.Now, this);

            var website = Sitecore.Configuration.Factory.GetSite(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName);
            website.Database = commandItem.Database;
            using (new Sitecore.Sites.SiteContextSwitcher(website))
            {
                // moved injection under context switcher in order to have access to Sitecore.Context
                _sendNotificationEmailService = DependencyResolver.Current.GetService<ISendNotificationEmailService>();

                try
                {
                    if (_sendNotificationEmailService != null)
                    {
                        _sendNotificationEmailService.SendNotificationEmail();
                    }
                    Log.Info("Notification Email Scheduler Finished Run at " + DateTime.Now, this);
                }
                catch (Exception ex)
                {
                    Log.Error("Notification Scheduler Exception:" + ex.InnerException?.Message, this);
                }
            }
        }
    }
}