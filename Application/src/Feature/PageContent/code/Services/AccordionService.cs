using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Services
{
    public class AccordionService : IAccordionService
    {
        public AccordionModel GetAccordionContent()
        {
            var accordionModel = new AccordionModel();

            var contextItem = GetRenderingContextItem();

            if (contextItem != null)
            {
                var isTabActive = contextItem.Fields[Templates.Accordion.Fields.IsTabActive].Value;

                accordionModel.IsFirstTabActive = isTabActive.Equals("1");
            }

            accordionModel.Tabs = GetRenderingItems();

            return accordionModel;
        }

        private Item GetRenderingContextItem()
        {
            try
            {
                return ItemExtensions.GetRenderingDataSourceItem();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }
            return null;
        }

        private IEnumerable<Item> GetRenderingItems()
        {
            try
            {
                return ItemExtensions.GetMultilistItems(RenderingContext.CurrentOrNull.Rendering.Item, Templates.Accordion.Fields.Tabs);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }
            return new List<Item>();
        }
    }
}