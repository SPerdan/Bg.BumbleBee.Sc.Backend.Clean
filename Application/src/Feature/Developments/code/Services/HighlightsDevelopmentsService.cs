using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Services
{
    public class HighlightsDevelopmentsService : IHighlightsDevelopmentsService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDevelopmentsService _developmentsService;

        public HighlightsDevelopmentsService(IDevelopmentsRepository developmentsRepository,
            IDevelopmentsService developmentsService)
        {
            _developmentsRepository = developmentsRepository;
            _developmentsService = developmentsService;
        }

        public IEnumerable<DevelopmentBaseData> GetHighlightsDevelopments()
        {
            var resultsList = new List<DevelopmentBaseData>();

            var dataSourceItem = _developmentsRepository.GetRenderingDataSourceItem();

            var highlightsDevelopmentsItems = ItemExtensions.GetMultilistItems(dataSourceItem,
                Templates.HighlightsDevelopments.Fields.DevelopmentsList);

            if (highlightsDevelopmentsItems == null || !highlightsDevelopmentsItems.Any())
            {
                return resultsList;
            }

            foreach (var developmentItem in highlightsDevelopmentsItems)
            {
                var developmentBaseModel = _developmentsRepository.GetDevelopmentBaseData(developmentItem);

                if (developmentBaseModel == null)
                {
                    continue;
                }

                var relatedDynamicsItem = _developmentsService.GetRelatedDynamicsItem(developmentItem);

                developmentBaseModel.PriceRange = _developmentsService.GetDevelopmentPriceRange(string.Empty, relatedDynamicsItem, out int count);

                resultsList.Add(developmentBaseModel);
            }

            return resultsList;
        }
    }
}