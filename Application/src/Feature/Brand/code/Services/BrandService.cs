using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;

namespace BG.Feature.Brand.Services
{
    public class BrandService : IBrandService
    {
        public IEnumerable<Item> GetBrands()
        {
            try
            {
                return ItemExtensions.GetMultilistItems(RenderingContext.CurrentOrNull.Rendering.Item, Templates.BrandsList.Fields.Brands);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<Item>();
        }
    }
}