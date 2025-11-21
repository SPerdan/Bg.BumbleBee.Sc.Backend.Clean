using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Services
{
    public class CarouselCardsService : ICarouselCardsService
    {
        public CarouselCards PopulateCarouselCards()
        {
            try
            {
                var selectedItems = ItemExtensions.GetMultilistItems(RenderingContext.CurrentOrNull.Rendering.Item, Templates.CarouselCardsContainer.Fields.CarouselCards);

                var model = new CarouselCards
                {
                    SelectedCards = selectedItems ?? new List<Item>()
                };

                return model;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }
    }
}