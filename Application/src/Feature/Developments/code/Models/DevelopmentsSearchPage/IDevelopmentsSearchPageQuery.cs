using BG.Foundation.AzureSearch.Models.AzureSearch;

namespace BG.Feature.Developments.Models.DevelopmentsSearchPage
{
    public interface IDevelopmentsSearchPageQuery : IQuery
    {
        string SelectedBedroomNo { get; set; }
        string SelectedPrice { get; set; }
        string SelectedPropertyType { get; set; }
    }
}
