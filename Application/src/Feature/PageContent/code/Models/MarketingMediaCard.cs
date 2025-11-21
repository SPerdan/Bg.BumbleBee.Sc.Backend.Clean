using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class MarketingMediaCard
    {
        public Item MarketingMediaItem { get; set; }
        public string EmptyComponentMessage { get; set; }

        public List<Item> MarketingMediaItems { get; set; }
    }
}