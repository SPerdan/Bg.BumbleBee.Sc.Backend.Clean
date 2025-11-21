using BG.Foundation.DataExchange.PublishStep;
using Sitecore.Data;
using Sitecore.DataExchange.Contexts;
using Sitecore.DataExchange.DataAccess;
using Sitecore.DataExchange.Extensions;
using Sitecore.DataExchange.Providers.Sc.DataAccess.Readers;
using Sitecore.DataExchange.Providers.Sc.Plugins;
using Sitecore.DataExchange.Repositories;
using Sitecore.Services.Core.Diagnostics;
using Sitecore.Services.Core.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace BG.Foundation.DataExchange.ResolveSitecoreItemStep
{
    [ExcludeFromCodeCoverage]
    public class ResolveSitecoreItemStepProcessorEx : Sitecore.DataExchange.Providers.Sc.Processors.PipelineSteps.ResolveSitecoreItemStepProcessor
    {
        protected override ItemModel DoSearch(
            object value,
            ResolveSitecoreItemSettings resolveItemSettings,
            IItemModelRepository repository,
            PipelineContext pipelineContext,
            ILogger logger)
        {
            if (!(this.GetValueReader(resolveItemSettings.MatchingFieldValueAccessor) is SitecoreItemFieldReader valueReader))
            {
                this.Log(logger.Error, pipelineContext, "The matching field value accessor is not a valid Sitecore item field reader.", Array.Empty<string>());
                return (ItemModel)null;
            }
            string str = this.ConvertValueForSearch(value);
            this.Log(logger.Debug, pipelineContext, "Value converted for search.", new string[3]
            {
                "field: " + valueReader.FieldName,
                string.Format("original value: {0}", value),
                "converted value: " + str
            });
            this.Log(logger.Debug, pipelineContext, "Starting search for item.", new string[2]
            {
                "field: " + valueReader.FieldName,
                "value: " + str
            });
            ItemSearchSettings settings = new ItemSearchSettings();
            settings.SearchFilters.Add(new SearchFilter()
            {
                FieldName = valueReader.FieldName,
                Value = str,
            });
            settings.SearchFilters.Add(new SearchFilter()
            {
                FieldName = "TemplateID",
                Value = resolveItemSettings.TemplateForNewItem.ToString()
            });

            IEnumerable<ItemModel> source = repository.Search(settings);
            
            if (source.Any())
            {
                this.Log(logger.Debug, pipelineContext, "Items found: ",
                    source.Select(t => "ItemId = " + t.GetItemId()).ToArray());
                if (source.Count() > 1)
                {
                    this.Log(logger.Debug, pipelineContext, "Duplicates found for:", valueReader.FieldName, str);
                }
            }
            else
            {
                this.Log(logger.Debug, pipelineContext, "Items not found.", Array.Empty<string>());
            }

            

            PublishItemSettings.NewItems = true;
            return source.FirstOrDefault();
        }
        private IValueReader GetValueReader(IValueAccessor config) => config?.ValueReader;
    }
}