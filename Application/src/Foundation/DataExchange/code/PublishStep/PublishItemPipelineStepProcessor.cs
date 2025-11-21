using Sitecore.Data;
using Sitecore.DataExchange.Attributes;
using Sitecore.DataExchange.Contexts;
using Sitecore.DataExchange.Extensions;
using Sitecore.DataExchange.Models;
using Sitecore.DataExchange.Plugins;
using Sitecore.DataExchange.Providers.Sc.Processors.PipelineSteps;
using Sitecore.Publishing;
using Sitecore.Services.Core.Diagnostics;
using Sitecore.Services.Core.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace BG.Foundation.DataExchange.PublishStep
{
    [ExcludeFromCodeCoverage]
    [RequiredPipelineStepPlugins(typeof(PublishItemSettings), typeof(DataLocationSettings), typeof(EndpointSettings))]
    public class PublishItemPipelineStepProcessor : UpdateSitecoreItemStepProcessor
    {
        protected override void ProcessPipelineStep(PipelineStep pipelineStep, PipelineContext pipelineContext, ILogger logger)
        {
            if (pipelineStep == null) throw new ArgumentNullException(nameof(pipelineStep));
            if (pipelineContext == null) throw new ArgumentNullException(nameof(pipelineContext));
            if (logger == null) throw new ArgumentNullException(nameof(logger));
            if (!PublishItemSettings.NewItems) return;

            var publishItemSettings = pipelineStep.GetPlugin<PublishItemSettings>();
            List<ItemModel> itemsToPublish;
            if (publishItemSettings.ItemModel != null)
            {
                itemsToPublish = new List<ItemModel> { publishItemSettings.ItemModel };
            }
            else
            {
                logger.Debug($"No direct item reference was specified in the pipeline step, so we are looking in the DataLocation field instead. (pipeline step: {pipelineStep.Name}, pipeline step identifier: {pipelineStep.Identifier})");
                itemsToPublish = GetTargetObjectAsItemModels(pipelineStep, pipelineContext, logger).ToList();
            }

            if (!itemsToPublish.Any())
            {
                logger.Error($"No available items to publish. (pipeline step: {pipelineStep.Name}, pipeline step identifier: {pipelineStep.Identifier})");
                return;
            }

            var endpointSettings = pipelineStep.GetEndpointSettings();
            const string sourceDatabaseName = BumbleBeeScSettings.Constants.SitecoreTerms.Master;
            if (string.IsNullOrEmpty(sourceDatabaseName))
            {
                logger.Error($"No available item repository from which to publish. (pipeline step: {pipelineStep.Name}, pipeline step identifier: {pipelineStep.Identifier}, endpointSettings.EndpointFrom?.Name: {endpointSettings.EndpointFrom?.Name}");
            }
            else
            {
                var sourceDatabase = Database.GetDatabase(sourceDatabaseName);
                var targetDatabases = publishItemSettings.TargetDatabaseNames.Select(Database.GetDatabase).ToArray();
                foreach (var itemModel in itemsToPublish)
                {
                    var itemId = itemModel.GetItemId();
                    var item = sourceDatabase.GetItem(ID.Parse(itemId));
                    if (item == null)
                    {
                        logger.Error($"Unable to retrieve item to publish from {sourceDatabase.Name} database ({itemId}). (pipeline step: {pipelineStep.Name}, pipeline step identifier: {pipelineStep.Identifier})");
                        continue;
                    }
                    PublishManager.PublishItem(item, targetDatabases, sourceDatabase.Languages, true, true, false);
                    logger.Debug($"Published item {itemId} to {string.Join(", ", publishItemSettings.TargetDatabaseNames)}. (pipeline step: {pipelineStep.Name}, pipeline step identifier: {pipelineStep.Identifier})");
                }
            }

            PublishItemSettings.NewItems = false;
        }
    }
}