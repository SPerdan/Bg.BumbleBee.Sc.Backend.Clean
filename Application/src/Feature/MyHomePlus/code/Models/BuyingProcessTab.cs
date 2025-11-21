using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models
{
    [ExcludeFromCodeCoverage]
    public class BuyingProcessTab
    {
        public Item Item { get; set; }
        public string LeftContent { get; set; }
        public string RightContent { get; set; }
        public LinkField PrimaryButtonLink { get; set; }
        public string ContactButtonLink { get; set; }
        public string ContactButtonLabel { get; set; }
        public bool ShowContactButton { get; set; }
        public BuyingProcessPurchaseStatus PurchaseStatus { get; set; }
    }
}