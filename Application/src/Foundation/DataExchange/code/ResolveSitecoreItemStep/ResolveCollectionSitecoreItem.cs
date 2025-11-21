using BG.Foundation.DataExchange.PublishStep;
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
using Sitecore.Data.Items;

namespace BG.Foundation.DataExchange.ResolveSitecoreItemStep
{
    [ExcludeFromCodeCoverage]
    public class ResolveCollectionSitecoreItem : Sitecore.DataExchange.Providers.Sc.Processors.PipelineSteps.
        ResolveSitecoreItemStepProcessor
    {
        protected override ItemModel DoSearch(
            object value,
            ResolveSitecoreItemSettings resolveItemSettings,
            IItemModelRepository repository,
            PipelineContext pipelineContext,
            ILogger logger)
        {
            var masterDb = Sitecore.Configuration.Factory.GetDatabase(BumbleBeeScSettings.Constants.SitecoreTerms.Master);
            var collectionId = value.ToString();
            // Deletes the existing mapping entries for a collection.
            var collectionMappingsItem = masterDb.GetItem(SitecoreItems.CollectionPropertyMappingsFolder);
            foreach (Item collectionMappingItem in collectionMappingsItem.Children)
            {
                var colId = collectionMappingItem[Constants.CollectionMappingItems.CollectionId];
                if (colId.Equals(collectionId))
                {
                    collectionMappingItem.Delete();
                }
            }

            if (!(GetValueReader(resolveItemSettings.MatchingFieldValueAccessor) is SitecoreItemFieldReader valueReader))
            {
                this.Log(logger.Error, pipelineContext, "The matching field value accessor is not a valid Sitecore item field reader.", Array.Empty<string>());
                return (ItemModel)null;
            }
            string str = ConvertValueForSearch(value);
            Log(logger.Debug, pipelineContext, "Value converted for search.", $"field: {valueReader.FieldName}", $"original value: {value}", $"converted value: {str}");
            Log(logger.Debug, pipelineContext, "Starting search for item.", $"field: {valueReader.FieldName}", $"value: {str}");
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
                Log(logger.Debug, pipelineContext, "Items found: ",
                    source.Select(t => "ItemId = " + t.GetItemId()).ToArray());
                if (source.Count() > 1)
                {
                    Log(logger.Debug, pipelineContext, "Duplicates found for:", valueReader.FieldName, str);
                }
            }
            else
            {
                Log(logger.Debug, pipelineContext, "Items not found.", Array.Empty<string>());
            }



            PublishItemSettings.NewItems = true;
            return source.FirstOrDefault();

        }
        private IValueReader GetValueReader(IValueAccessor config) => config?.ValueReader;
    }
}