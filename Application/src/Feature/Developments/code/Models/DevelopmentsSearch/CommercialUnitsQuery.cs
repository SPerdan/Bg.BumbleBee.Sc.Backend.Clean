using Sitecore.Data;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class CommercialUnitsQuery : ICommercialUnitsQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public Dictionary<string, string[]> Facets { get; set; }
        public int Page { get; set; }
        public ID CommercialUnitId { get; set; }
    }
}