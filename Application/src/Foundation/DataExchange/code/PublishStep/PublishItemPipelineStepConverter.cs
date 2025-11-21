using Sitecore.DataExchange;
using Sitecore.DataExchange.Attributes;
using Sitecore.DataExchange.Converters.PipelineSteps;
using Sitecore.DataExchange.Extensions;
using Sitecore.DataExchange.Models;
using Sitecore.DataExchange.Plugins;
using Sitecore.DataExchange.Repositories;
using Sitecore.Services.Core.Model;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace BG.Foundation.DataExchange.PublishStep
{
    [ExcludeFromCodeCoverage]
    [SupportedIds("{1110358A-7EB2-40AB-A38B-81D43AC56908}")]
    public class PublishItemPipelineStepConverter : BasePipelineStepConverter
    {
        public PublishItemPipelineStepConverter(IItemModelRepository repository) : base(repository) { }

        private void AddPublishItemSettings(ItemModel source, PipelineStep pipelineStep)
        {
            if (pipelineStep == null)
            {
                throw new ArgumentNullException(nameof(pipelineStep));
            }

            var publishingTargets = GetReferencesAsModels(source, Constants.PublishItemPipelineStep.PublishingTarget).ToList();
            if (!publishingTargets.Any())
            {
                Context.Logger.Error($"No publishing targets were selected for the pipeline step. (pipeline step: {pipelineStep.Name}, pipeline step item: {source.GetItemId()}, field: Publishing Targets)");
                return;
            }

            var settings = new PublishItemSettings
            {
                ItemModel = GetReferenceAsModel(source, Constants.PublishItemPipelineStep.Item),
                TargetDatabaseNames = publishingTargets.Select(model => GetStringValue(model, Constants.PublishItemPipelineStep.TargetDatabase)).ToArray(),
                PublishSubitems = GetBoolValue(source, Constants.PublishItemPipelineStep.PublishSubitems)
            };

            pipelineStep.AddPlugin(settings);
        }

        private void AddDataLocationSettings(ItemModel source, PipelineStep pipelineStep)
        {
            if (pipelineStep == null)
            {
                throw new ArgumentNullException(nameof(pipelineStep));
            }

            var settings = new DataLocationSettings
            {
                DataLocation = GetGuidValue(source, Constants.PublishItemPipelineStep.ItemLocation)
            };
            pipelineStep.AddPlugin(settings);
        }

        private void AddEndpointSettings(ItemModel source, PipelineStep pipelineStep)
        {
            var settings = new EndpointSettings();
            var endpoint = ConvertReferenceToModel<Endpoint>(source, Constants.PublishItemPipelineStep.EndpointFrom);
            if (endpoint != null)
            {
                settings.EndpointFrom = endpoint;
            }

            pipelineStep.AddPlugin(settings);
        }

        protected override void AddPlugins(ItemModel source, PipelineStep pipelineStep)
        {
            this.AddPublishItemSettings(source, pipelineStep);
            this.AddDataLocationSettings(source, pipelineStep);
            this.AddEndpointSettings(source, pipelineStep);
        }
    }
}