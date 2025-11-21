using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation.Models.MhpPropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class MhpPropertySearchQuery : IMhpPropertySearchQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public string SiteCode { get; set; }
        public string PlotCode { get; set; }
    }
}