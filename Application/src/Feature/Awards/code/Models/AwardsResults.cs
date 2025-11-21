using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Awards.Models
{
    [ExcludeFromCodeCoverage]
    public class AwardsResults
    {
        public List<AwardItem> AwardsItems { get; set; }
        public int TotalNumberResults { get; set; }
    }
}