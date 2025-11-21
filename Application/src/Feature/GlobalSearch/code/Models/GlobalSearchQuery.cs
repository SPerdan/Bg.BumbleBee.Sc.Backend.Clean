using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GlobalSearch.Models
{
    [ExcludeFromCodeCoverage]
    public class GlobalSearchQuery : IGlobalSearchQuery
    {
        public string QueryText { get; set; }

        public int NoOfResults { get; set; }

        public int Page { get; set; } = 1;
    }
}