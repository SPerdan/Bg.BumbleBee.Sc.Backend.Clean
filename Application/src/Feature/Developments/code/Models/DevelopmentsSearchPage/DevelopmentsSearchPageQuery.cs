using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearchPage
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsSearchPageQuery : IDevelopmentsSearchPageQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public string SelectedBedroomNo { get; set; }
        public string SelectedPrice { get; set; }
        public string SelectedPropertyType { get; set; }
    }
}