using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models
{
    [ExcludeFromCodeCoverage]
    public class UserEmailAddress
    {
        [JsonProperty(PropertyName = "emailAddress")]
        public string EmailAddress { get; set; }
    }
}