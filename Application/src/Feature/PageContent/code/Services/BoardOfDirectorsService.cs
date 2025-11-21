using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Services
{
    public class BoardOfDirectorsService : IBoardOfDirectorsService
    {
        public IEnumerable<Item> GetBoardOfDirectorsItems()
        {
            try
            {
                return ItemExtensions.GetMultilistItems(RenderingContext.CurrentOrNull.Rendering.Item, Templates.BoardOfDirectors.Fields.BoardOfDirectorsSelectItems);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }
            return new List<Item>();
        }
    }
}