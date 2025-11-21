using Sitecore.Diagnostics;
using Sitecore.Tasks;
using System;
using System.Globalization;

namespace BG.Foundation.Utilities.Extensions
{
    public static class DatetimeHelper
    {
        public static string GetLongSuffixedDateFormat(DateTime date)
        {
            return $"dd'{NumericalHelper.GetOrdinalIndicator(date.Day)}' MMMM yyyy";
        }

        public static TimeSpan? ParseTimeFrame(string time)
        {
            if (DateTime.TryParseExact(time, Constants.CustomScheduler.TimeSpanFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var dt))
            {
                return dt.TimeOfDay;
            }

            Log.Error($"Custom Scheduler Error: {time} is not in the valid format", typeof(DatetimeHelper));
            return null;
        }

        public static bool SchedulerIsDue(ScheduleItem scheduleItem, TimeSpan after, TimeSpan before, DateTime dateTimeNow)
        {
            var datetimeAfter = dateTimeNow.Date.Add(after);
            var datetimeBefore = dateTimeNow.Date.Add(before);
            var lastRun = Sitecore.DateUtil.ToServerTime(scheduleItem.LastRun);

            return datetimeAfter <= dateTimeNow && datetimeBefore >= dateTimeNow &&
                   !(datetimeAfter <= lastRun && datetimeBefore >= lastRun);
        }
    }
}