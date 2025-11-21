using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.FilingCabinet
{
    [ExcludeFromCodeCoverage]
    public class TabItem
    {
        public TabItem()
        {
            DocumentCount = Constants.FilingCabinet.DocumentCountDefault;
        }

        public Item Item { get; set; }
        public string DocumentCount { get; set; }
    }
}