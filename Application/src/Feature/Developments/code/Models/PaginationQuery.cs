using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PaginationQuery
    {
        public int Page { get; set; }
        public int NoOfResults { get; set; }
    }
}