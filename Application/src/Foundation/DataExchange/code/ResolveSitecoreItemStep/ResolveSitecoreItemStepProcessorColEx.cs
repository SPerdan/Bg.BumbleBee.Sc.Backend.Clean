using BG.Foundation.DataExchange.PublishStep;
using Sitecore.DataExchange.Contexts;
using Sitecore.DataExchange.DataAccess;
using Sitecore.DataExchange.Providers.Sc.DataAccess.Readers;
using Sitecore.DataExchange.Providers.Sc.Plugins;
using Sitecore.DataExchange.Repositories;
using Sitecore.Services.Core.Diagnostics;
using Sitecore.Services.Core.Model;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange.ResolveSitecoreItemStep
{
    [ExcludeFromCodeCoverage]
    public class ResolveSitecoreItemStepProcessorColEx : Sitecore.DataExchange.Providers.Sc.Processors.PipelineSteps.ResolveSitecoreItemStepProcessor
    {
        protected override ItemModel DoSearch(
            object value,
            ResolveSitecoreItemSettings resolveItemSettings,
            IItemModelRepository repository,
            PipelineContext pipelineContext,
            ILogger logger)
        {
            //Collection Properties
            if (!(GetValueReader(resolveItemSettings.MatchingFieldValueAccessor) is SitecoreItemFieldReader valueReader))
            {
                Log(logger.Error, pipelineContext, "The matching field value accessor is not a valid Sitecore item field reader.", Array.Empty<string>());
                return null;
            }
            string str = ConvertValueForSearch(value);
            Log(logger.Debug, pipelineContext, "Value converted for search.", $"field: {valueReader.FieldName}", $"original value: {value}", $"converted value: {str}");
            Log(logger.Debug, pipelineContext, "Starting search for item.", $"field: {valueReader.FieldName}", $"value: {str}");
            ItemSearchSettings settings = new ItemSearchSettings();
            PublishItemSettings.NewItems = true;
            return null;
        }
        private IValueReader GetValueReader(IValueAccessor config) => config?.ValueReader;
    }
}