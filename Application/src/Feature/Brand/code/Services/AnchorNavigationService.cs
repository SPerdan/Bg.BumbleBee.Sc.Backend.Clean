using BG.Feature.Brand.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;

namespace BG.Feature.Brand.Services
{
    public class AnchorNavigationService : IAnchorNavigationService
    {
        public AnchorNavigation MapSitecoreItems()
        {
            var model = new AnchorNavigation
            {
                Brands = GetBrands(),
                AnchorNavigationBrand = ItemExtensions.GetRenderingDataSourceItem()
            };

            return model;
        }

        private IEnumerable<Item> GetBrands()
        {
            try
            {
                return ItemExtensions.GetMultilistItems(RenderingContext.CurrentOrNull.Rendering.Item, Templates.AnchorNavigation.Fields.Brands);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<Item>();
        }
    }
}