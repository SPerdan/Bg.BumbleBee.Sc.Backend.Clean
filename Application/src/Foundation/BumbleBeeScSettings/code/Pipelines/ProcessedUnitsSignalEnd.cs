using Sitecore.Jobs;
using System.Diagnostics.CodeAnalysis;
namespace BG.Foundation.BumbleBeeScSettings.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class ProcessedUnitsSignalEnd
    {
        public static void SignalEnd(JobArgs args)
        {
            var job = args.Job;
            if (job.Status.Processed > 0)
            {
                job.Status.LogInfo("Job ended: {0} (units processed: {1})", job.DisplayName, job.Status.Processed);
            }
            else
            {
                job.Status.LogInfo("Job ended: {0}", job.DisplayName);
            }
        }
    }
}