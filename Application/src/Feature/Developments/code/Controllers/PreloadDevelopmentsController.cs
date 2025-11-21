using BG.Feature.Developments.Services;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class PreloadDevelopmentsController : Controller
    {
        private readonly IPreloadDevelopmentsService _preloadDevelopmentsService;

        public PreloadDevelopmentsController(IPreloadDevelopmentsService preloadDevelopmentsService)
        {
            _preloadDevelopmentsService = preloadDevelopmentsService;
        }

        public string PreloadDevelopments()
        {
            var returnHTML = string.Empty;
            var currentPageItem = RenderingContext.CurrentOrNull.Rendering.Item;
            var currentPageItemName = string.Empty;

            switch (currentPageItem.ID.ToString())
            {
                case Constants.TemplateIds.CommercialUnitsId:
                    currentPageItemName = Constants.DevelopmentsListStatus.Commercial;
                    break;

                case Constants.TemplateIds.CompletedId:
                    currentPageItemName = Constants.DevelopmentsListStatus.Completed;
                    break;

                case Constants.TemplateIds.ForthcomingId:
                    currentPageItemName = Constants.DevelopmentsListStatus.Forthcoming;
                    break;

                case Constants.TemplateIds.ReadyToMoveId:
                    currentPageItemName = Constants.DevelopmentsListStatus.ReadyToMove;
                    break;

                default:
                    currentPageItemName = currentPageItem.Name.Replace(" ", "-").ToLower();
                    break;
            }

            var preloadDevelopmentsCount = 0;
            int.TryParse(currentPageItem.Fields[Templates.PreloadDevelopments.PreloadCount.Fields.PreloadDevelopmentsCountValue]?.Value, out preloadDevelopmentsCount);

            if (preloadDevelopmentsCount > 0)
            {
                try
                {
                    switch (currentPageItem.TemplateID.ToString())
                    {
                        case Constants.TemplateIds.DevelopmentCountyPageId:
                            returnHTML = _preloadDevelopmentsService.GetPreloadCountyDevelopments(preloadDevelopmentsCount, currentPageItemName);
                            break;

                        case Constants.TemplateIds.DevelopmentCityPageId:
                            returnHTML = _preloadDevelopmentsService.GetPreloadCityDevelopments(preloadDevelopmentsCount, currentPageItemName);
                            break;

                        case Constants.TemplateIds.OtherDevelopmentsProjectsId:
                            if (currentPageItem.ID.ToString() == Constants.TemplateIds.CommercialUnitsId)
                            {
                                returnHTML = _preloadDevelopmentsService.GetPreloadCommercialDevelopments(preloadDevelopmentsCount);
                            }
                            else
                            {
                                returnHTML = _preloadDevelopmentsService.GetPreloadDevelopmentsFiltered(preloadDevelopmentsCount, currentPageItemName);
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"Error - PreloadDevelopments() - {ex.Message}", this);
                    returnHTML = string.Empty;
                }
            }

            return returnHTML;
        }
    }
}