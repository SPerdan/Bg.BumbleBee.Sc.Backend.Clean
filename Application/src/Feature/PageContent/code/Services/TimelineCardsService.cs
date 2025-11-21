using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Services
{
    public class TimelineCardsService : ITimelineCardsService
    {
        public IEnumerable<Item> PopulateTimelineCards()
        {
            try
            {
                var selectedItems =
                    ItemExtensions.GetMultilistItems(RenderingContext.CurrentOrNull.Rendering.Item, Templates.TimelineCardsContainer.Fields.TimelineCards);

                return selectedItems;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<Item>();
        }
    }
}