using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models.SitecoreForms
{
    [ExcludeFromCodeCoverage]
    public class GdprDynamicsModel
    {

        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("gdprEmail")]
        public bool GdprEmail { get; set; }

        [JsonProperty("gdprPost")]
        public bool GdprPost { get; set; }

        [JsonProperty("gdprphone")]
        public bool GdprPhone { get; set; }

        [JsonProperty("gdprText")]
        public bool GdprText { get; set; }

        [JsonProperty("gdprpPptcDate")]
        public string GdprpPptcDate { get; set; }
    }
}