using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.SitecoreForms
{
    [ExcludeFromCodeCoverage]
    public class RequestInterestModel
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

        [JsonProperty("recommendAFriendEMail")]
        public string RecommendFriendEmail { get; set; }

        [JsonProperty("gaClientId")]
        public string GAClientID { get; set; }

        [JsonProperty("address1_line1")]
        public string FirstAddressLine { get; set; }  
        
        [JsonProperty("address1_city")]
        public string TownCity { get; set; }

        [JsonProperty("address1_postalcode")]
        public string Postcode { get; set; }

        [JsonProperty("ebecs_country")]
        public string Country { get; set; }

        [JsonProperty("address1_line2")]
        public string SecondAddressLine { get; set; }

        [JsonProperty("address1_county")]
        public string County { get; set; }
    }
}