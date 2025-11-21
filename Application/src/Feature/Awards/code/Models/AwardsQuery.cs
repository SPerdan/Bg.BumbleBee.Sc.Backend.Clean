using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Awards.Models
{
    [ExcludeFromCodeCoverage]
    public class AwardsQuery : IAwardsQuery
    {
        public int Page { get; set; } = 1;

        public int NoOfResults { get; set; }

        public int AwardYear { get; set; }

        public string QueryText { get; set; }
    }
}