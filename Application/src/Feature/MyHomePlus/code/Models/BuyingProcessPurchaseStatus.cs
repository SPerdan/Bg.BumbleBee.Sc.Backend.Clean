using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models
{
    [ExcludeFromCodeCoverage]
    public class BuyingProcessPurchaseStatus
    {
        public string Status { get; set; }
        
        public int StatusId { get; set; }

        public string Stage { get; set; }
    }
}