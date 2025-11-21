using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentNameSuggestionsResult
    {
        public IEnumerable<DevelopmentNameSuggestions> Items { get; set; }
    }
}