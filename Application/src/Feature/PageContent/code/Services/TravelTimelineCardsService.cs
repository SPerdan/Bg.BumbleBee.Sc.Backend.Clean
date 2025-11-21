using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Repositories;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Linq;

namespace BG.Feature.PageContent.Services
{
    public class TravelTimelineCardsService : ITravelTimelineCardsService
    {
        private readonly IPageContentRepository _pageContentRepository;

        public TravelTimelineCardsService(IPageContentRepository pageContentRepository)
        {
            _pageContentRepository = pageContentRepository;
        }

        public TravelTimelineContainer PopulateTravelTimelineCards()
        {
            try
            {
                if (RenderingContext.CurrentOrNull.Rendering.Item != null)
                {
                    var TravelTimeLineColour = RenderingContext.CurrentOrNull.Rendering.Item
                                                    .Fields[Templates.TravelTimelineCardsFolder.Fields.TravelTimelineThemeColour].Value;

                    return new TravelTimelineContainer
                    {
                        TravelTimelineThemeColour = string.IsNullOrEmpty(TravelTimeLineColour) ? "" : "#" + TravelTimeLineColour,
                        TravelTimelineCards = _pageContentRepository.GetTravelTimelineCards(
                                                    RenderingContext.CurrentOrNull.Rendering.Item.GetChildren()
                                                        .Where(x => x.TemplateID == Templates.TravelTimelineCard.ID).ToList()
                                                )
                    };
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

    }
}