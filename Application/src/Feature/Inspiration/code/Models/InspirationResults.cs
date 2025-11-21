using BG.Foundation.Common.Models;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration.Models
{
    [ExcludeFromCodeCoverage]
    public class InspirationResults : PaginationModel
    {
        public IEnumerable<InspirationItem> InspirationItems { get; set; }

        public InspirationFilters InspirationFilters { get; set; }
    }
}