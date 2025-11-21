using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class DownloadContentCard
    {
        public Item CardItem { get; set; }
        public List<Item> DownloadCards { get; set; }
        public string EmptyComponentMessage { get; set; }
        public Item interactiveItem { get; set; }
        public string interactiveTitle { get; set; }
    }
}