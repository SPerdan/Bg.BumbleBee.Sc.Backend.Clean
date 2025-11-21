using BG.Foundation.Utilities.Extensions;
using Sitecore.Data;
using Sitecore.DataExchange.Local.Tasks;
using Sitecore.Diagnostics;
using Sitecore.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.DataExchange.Tasks
{
    public class RunCollectionPipelineBatchesEx : RunSelectedPipelineBatches
    {
        protected override IEnumerable<ID> GetPipelineBatchIDs(CommandItem command)
        {
            var currentScopeDb = Sitecore.Configuration.Factory.GetDatabase(BumbleBeeScSettings.Constants.SitecoreTerms.Master);
            ScheduleItem schedule = currentScopeDb.GetItem(DataExchange.Tasks.DynamicsCollectionsImport);
            
            var timeFrameStart = DatetimeHelper.ParseTimeFrame(command.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart]);
            var timeFrameEnd = DatetimeHelper.ParseTimeFrame(command.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd]);
            var dateAndTimeNow = DateTime.Now;
            if (timeFrameStart == null || timeFrameEnd == null ||
                !DatetimeHelper.SchedulerIsDue(schedule, timeFrameStart.Value, timeFrameEnd.Value, dateAndTimeNow))
            {
                string scheduleRule = schedule.Schedule.Value;
                string[] scheduleArr = StringExtensions.ConvertStringToArray(scheduleRule, '|');
                string repeatInStr = "";
                if(scheduleArr.Length == 4)
                {
                    repeatInStr = StringExtensions.ConvertStringToArray(scheduleArr[3], ':')[0];
                }
                Log.Info($"Dynamics Collection Import - Task paused from: {timeFrameStart} to: {timeFrameEnd} and repeat in {repeatInStr} hours", this);
                return Enumerable.Empty<ID>();
            }
            
            return base.GetPipelineBatchIDs(command);
        }
    }
}