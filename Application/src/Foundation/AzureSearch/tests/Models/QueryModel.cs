using BG.Foundation.AzureSearch.Models.AzureSearch;

namespace BG.Foundation.AzureSearch.Tests.Models
{
    public class QueryModel : IQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
    }
}
