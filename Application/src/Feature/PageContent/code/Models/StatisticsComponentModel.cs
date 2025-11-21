using BG.Foundation.BaseTemplates.Models;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class StatisticsComponentModel : ThemeSettings
    {
        public IEnumerable<Item> StatisticsComponentTiles { get; set; }
        public Item BackgroundImageItem { get; set; }
    }
}