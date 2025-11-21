using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class FindCallShare
    {
        public string FindAddress { get; set; }
        public CallTracking CallTracking { get; set; }
        public string CallDescription { get; set; }
        public Item DataSourceItem { get; set; }
    }
}