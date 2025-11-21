using Newtonsoft.Json;

namespace BG.Foundation.ExternalWebAPI.Tests.Models
{
    class RegisterInterestModel
    {

        [JsonProperty("referenceId")]
        public string ReferenceId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastname")]
        public string Lastname { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("docDate")]
        public string DocDate { get; set; }

        [JsonProperty("memo")]
        public string Memo { get; set; }

        [JsonProperty("trackTag")]
        public string TrackTag { get; set; }

        [JsonProperty("devid")]
        public string DevId { get; set; }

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
