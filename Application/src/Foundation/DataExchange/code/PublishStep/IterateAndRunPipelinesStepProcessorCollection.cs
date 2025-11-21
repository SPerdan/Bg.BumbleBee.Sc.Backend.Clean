using Sitecore.DataExchange.Attributes;
using Sitecore.DataExchange.Contexts;
using Sitecore.DataExchange.Extensions;
using Sitecore.DataExchange.Helpers;
using Sitecore.DataExchange.Models;
using Sitecore.DataExchange.Plugins;
using Sitecore.DataExchange.Processors.PipelineSteps;
using Sitecore.Services.Core.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange.PublishStep
{
    public class IterateAndRunPipelinesStepProcessorCollection : IterateAndRunPipelinesStepProcessor
    {
      [ExcludeFromCodeCoverage]
      protected override void ProcessPipelineStep(
      PipelineStep pipelineStep,
      PipelineContext pipelineContext,
      ILogger logger)
        {
            PipelinesSettings pipelinesSettings = pipelineStep.GetPipelinesSettings();
            if (pipelinesSettings == null || !pipelinesSettings.Pipelines.Any<Pipeline>())
            {
                this.Log(new Action<string>(logger.Error), pipelineContext, "Collection: Pipeline step processing will abort because the pipeline step has no sub-pipelines assigned.", Array.Empty<string>());
            }
            else
            {
                IEnumerable iterableData = this.GetIterableData(pipelineStep, pipelineContext, logger);
                if (iterableData == null)
                {
                    this.Log(new Action<string>(logger.Debug), pipelineContext, "Collection: Iterable data is null.", Array.Empty<string>());
                }
                else
                {
                    int count = 0;
                    try
                    {
                        Action<object> afterElementHandled = (Action<object>)(element => ++count);
                        MultithreadedOperationSettings plugin = pipelineStep.GetPlugin<MultithreadedOperationSettings>();
                        if (plugin == null ? this.IterateWithoutThreads(iterableData, pipelinesSettings.Pipelines, afterElementHandled, pipelineStep, pipelineContext, logger) : this.IterateWithThreads(plugin, iterableData, pipelinesSettings.Pipelines, afterElementHandled, pipelineStep, pipelineContext, logger))
                            this.Log(new Action<string>(logger.Debug), pipelineContext, string.Format("Collection {0} elements were iterated.", (object)count), Array.Empty<string>());
                        else
                            this.Log(new Action<string>(logger.Info), pipelineContext, string.Format("Collection {0} elements were iterated before the processor was interrupted.", (object)count), Array.Empty<string>());
                    }
                    catch (Exception ex)
                    {
                        this.LogException(ex, new Action<string>(logger.Error), pipelineContext, "Collection Exception while iterating data.", Array.Empty<string>());
                        pipelineContext.CriticalError = true;
                    }
                    if (count == 0)
                    {
                        //Start code to clear collection map entries
                        var masterDb = Sitecore.Configuration.Factory.GetDatabase(BumbleBeeScSettings.Constants.SitecoreTerms.Master);
                        // Deletes all the existing mapping entries for a collection.
                        var collectionMappingsItem = masterDb.GetItem(SitecoreItems.CollectionPropertyMappingsFolder);
                        foreach (Item collectionMappingItem in collectionMappingsItem.Children)
                        {
                            collectionMappingItem.Delete();
                        }
                        //End code to clear collection map entries
                    }
                }
            }
        }

    }
}