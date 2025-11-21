using Sitecore.DataExchange.Attributes;
using Sitecore.DataExchange.Contexts;
using Sitecore.DataExchange.DataAccess;
using Sitecore.DataExchange.Extensions;
using Sitecore.DataExchange.Models;
using Sitecore.DataExchange.Plugins;
using Sitecore.Services.Core.Diagnostics;
using System;
using Sitecore.DataExchange.Processors.PipelineSteps;

namespace BG.Foundation.DataExchange.SetUseDeltaSettingsPipelineStep
{
    [RequiredPipelineStepPlugins(new Type[] { typeof(UseDeltaSettings) })]
    public class SetUseDeltaSettingsPipelineStepProcessorEx : BasePipelineStepProcessor
    {
        protected override void ProcessPipelineStep(
            PipelineStep pipelineStep = null,
            PipelineContext pipelineContext = null,
            ILogger logger = null)
        {
            UseDeltaSettings useDeltaSettings = pipelineStep.GetUseDeltaSettings();
            if (useDeltaSettings == null)
                return;
            DateTime? nullable = this.ReadDateTime(useDeltaSettings, pipelineContext);
            if (!nullable.HasValue)
                return;
            DateRangeSettings newPlugin = new DateRangeSettingsHelper().Create(nullable.Value,
                useDeltaSettings.Operator, useDeltaSettings.Offset, useDeltaSettings.UnitOfTime, (Func<DateTime>)null);
            pipelineContext.AddPlugin<DateRangeSettings>(newPlugin);
        }
        private DateTime? ReadDateTime(
            UseDeltaSettings deltaSettings,
            PipelineContext pipelineContext)
        {
            if (deltaSettings != null && deltaSettings.ContextValueReader != null)
            {
                DataAccessContext context = new DataAccessContext();
                ReadResult readResult = deltaSettings.ContextValueReader.Read((object)pipelineContext, context);
                if (readResult.WasValueRead && readResult.ReadValue is DateTime)
                    return new DateTime?((DateTime)readResult.ReadValue);
            }
            return new DateTime?();
        }
    }
}