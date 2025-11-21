using BG.Foundation.AzureSearch.Models.AzureSearch;

namespace BG.Feature.Navigation.Models.MhpPropertiesSearch
{
    public interface IMhpPropertySearchQuery : IQuery
    {
        string SiteCode { get; set; }
        string PlotCode { get; set; }
    }
}
