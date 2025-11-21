using BG.Foundation.Common.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Awards.Models
{
    [ExcludeFromCodeCoverage]
    public class AwardsItemsModel : PaginationModel
    {
        [JsonProperty("awards")]
        public IEnumerable<AwardItem> AwardItems { get; set; }
    }
}