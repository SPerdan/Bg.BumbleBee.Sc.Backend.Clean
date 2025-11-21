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
    public class RunSelectedPipelineBatchesEx : RunSelectedPipelineBatches
    {
        protected override IEnumerable<ID> GetPipelineBatchIDs(CommandItem command)
        {
            var timeFrameStart = DatetimeHelper.ParseTimeFrame(command.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart]);
            var timeFrameEnd = DatetimeHelper.ParseTimeFrame(command.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd]);
            var timeNow = DateTime.Now.TimeOfDay;

            if (timeFrameStart != null && timeFrameEnd != null && timeNow >= timeFrameStart.Value && timeNow <= timeFrameEnd.Value)
            {
                Log.Info($"Dynamics Developments Import - Task paused from: {timeFrameStart} to: {timeFrameEnd}", this);
                return Enumerable.Empty<ID>();
            }

            return base.GetPipelineBatchIDs(command);
        }
    }
}