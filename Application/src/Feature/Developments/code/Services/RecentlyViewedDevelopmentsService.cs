using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public class RecentlyViewedDevelopmentsService : IRecentlyViewedDevelopmentsService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IPropertiesService _propertiesService;

        public RecentlyViewedDevelopmentsService(IDevelopmentsRepository developmentsRepository,
            IDevelopmentsService developmentsService,
            IPropertiesSearchService propertiesSearchService,
            IPropertiesService propertiesService)
        {
            _developmentsRepository = developmentsRepository;
            _developmentsService = developmentsService;
            _propertiesSearchService = propertiesSearchService;
            _propertiesService = propertiesService;
        }

        public IEnumerable<DevelopmentBaseData> GetRecentlyViewDevelopments()
        {
            var resultsList = new List<DevelopmentBaseData>();
            var developmentPageId = GetCurrentDevelopment();
            var recentlyViewedDevelopments =
                _developmentsRepository.GetRecentlyViewedDevelopmentListFromCookie(developmentPageId);
            if (recentlyViewedDevelopments == null)
            {
                return resultsList;
            }

            foreach (var id in recentlyViewedDevelopments)
            {
                var developmentItem = _developmentsRepository.GetItem(id);
                if (developmentItem == null)
                {
                    continue;
                }

                var developmentModel = _developmentsRepository.GetRecentlyViewedDevelopment(developmentItem);
                if (developmentModel == null)
                {
                    continue;
                }

                var relatedDynamicsItem = _developmentsService.GetRelatedDynamicsItem(developmentItem);

                developmentModel.PriceRange = _developmentsService.GetDevelopmentPriceRange(string.Empty, relatedDynamicsItem, out int count);
                resultsList.Add(developmentModel);
            }

            return resultsList;
        }


        private string GetCurrentDevelopment()
        {
            Item developmentPage = null;

            if (Context.Item.Template.ID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                developmentPage = Context.Item;
            }

            if (Context.Item.Template.ID.Equals(Templates.Pages.PhasePage.ID))
            {
                developmentPage = Context.Item.Parent;
            }

            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            if (!string.IsNullOrEmpty(developmentId))
            {
                if (ID.TryParse(developmentId, out var developmentPageId))
                {
                    developmentPage = _developmentsRepository.GetItem(developmentPageId);
                }

                if (ShortID.TryParse(developmentId, out var shortDevelopmentId))
                {
                    developmentPageId = shortDevelopmentId.ToID();
                    developmentPage = _developmentsRepository.GetItem(developmentPageId);
                }
            }

            return developmentPage?.ID.ToString() ?? string.Empty;
        }
    }
}