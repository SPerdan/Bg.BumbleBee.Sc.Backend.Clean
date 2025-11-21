using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace BG.Foundation.SessionManager.Models
{
    public class GtmLeadDataModel
    {
        [JsonProperty("id")]
        public string EnquiryId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string Lastname { get; set; }
    }
}