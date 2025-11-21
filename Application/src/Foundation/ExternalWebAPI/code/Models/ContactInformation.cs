using BG.Foundation.ADB2C.Models;
using BG.Foundation.ExternalWebAPI.Attributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models
{
    [Serializable]
    [ExcludeFromCodeCoverage]
    [DynamicsEntityReference(Name = "contacts")]
    public class ContactInformation
    {
        [JsonProperty(PropertyName = "ebecs_title@OData.Community.Display.V1.FormattedValue")]
        public string Title { get; set; }

        [JsonProperty(PropertyName = "firstname")]
        public string FirstName { get; set; }

        [JsonProperty(PropertyName = "lastname")]
        public string LastName { get; set; }

        [JsonProperty(PropertyName = "emailaddress1")]
        public string Email { get; set; }
        [JsonProperty(PropertyName = "emailaddress2")]
        public string SecondaryEmail { get; set; }

        [JsonProperty(PropertyName = "telephone2")]
        public string Phone { get; set; }
        [JsonProperty(PropertyName = "mobilephone")]
        public string Mobilephone { get; set; }


        [JsonProperty(PropertyName = "address1_line1")]
        public string Address1 { get; set; }

        [JsonProperty(PropertyName = "address1_line2")]
        public string Address2 { get; set; }
        [JsonProperty(PropertyName = "address1_line3")]
        public string Address3 { get; set; }

        [JsonProperty(PropertyName = "address1_city")]
        public string TownCity { get; set; }

        [JsonProperty(PropertyName = "address1_county")]
        public string County { get; set; }

        [JsonProperty(PropertyName = "address1_postalcode")]
        public string Postcode { get; set; }

        [JsonProperty(PropertyName = "_ebecs_country_value@OData.Community.Display.V1.FormattedValue")]
        public string Country { get; set; }
        [JsonProperty(PropertyName = "address2_line1")]
        public string CorrespondenceAddress1 { get; set; }

        [JsonProperty(PropertyName = "address2_line2")]
        public string CorrespondenceAddress2 { get; set; }
        [JsonProperty(PropertyName = "address2_line3")]
        public string CorrespondenceAddress3 { get; set; }

        [JsonProperty(PropertyName = "address2_city")]
        public string CorrespondenceTownCity { get; set; }

        [JsonProperty(PropertyName = "address2_county")]
        public string CorrespondenceCounty { get; set; }

        [JsonProperty(PropertyName = "address2_postalcode")]
        public string CorrespondencePostcode { get; set; }

        [JsonProperty(PropertyName = "_ebecs_correspondenceaddresscountry_value@OData.Community.Display.V1.FormattedValue")]
        public string CorrespondenceCountry { get; set; }

        [JsonProperty(PropertyName = "ebecs_legacyinternetuserid")]
        [EntityEditableMember()]
        public string ADB2CID { get; set; }
        public UserProfile CurrentUserProfile { get; set; }

        public string EmailADB2C => (CurrentUserProfile != null && !string.IsNullOrEmpty(CurrentUserProfile.Email)) ? CurrentUserProfile.Email : string.Empty;

        public IEnumerable<UserProperty> UserProperties { get; set; }
    }
}