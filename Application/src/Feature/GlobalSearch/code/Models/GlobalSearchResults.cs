using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GlobalSearch.Models
{
    [ExcludeFromCodeCoverage]
    public class GlobalSearchResults
    {
        public List<GlobalSearchItem> GlobalSearchItems { get; set; }
        public int TotalNumberResults { get; set; }
    }
}