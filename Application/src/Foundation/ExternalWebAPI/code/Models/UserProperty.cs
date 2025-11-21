using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models
{
    [Serializable]
    [ExcludeFromCodeCoverage]
    public class UserProperty
    {
        [JsonProperty(PropertyName = "estbuildcompletiondate")]
        public DateTime? EstBuildCompletionDate { get; set; }

        [JsonProperty(PropertyName = "sitecode")]
        public string SiteCode { get; set; }

        [JsonProperty(PropertyName = "purchaseid")]
        public Guid? PurchaseId { get; set; }

        [JsonProperty(PropertyName = "sqft")]
        public int? SquareFeet { get; set; }

        [JsonProperty(PropertyName = "noofbedrooms")]
        public string NoOfBedrooms { get; set; }

        [JsonProperty(PropertyName = "financeplotnumber")]
        public string FinancePlotNumber { get; set; }

        [JsonProperty(PropertyName = "purchasestatus")]
        public int? PurchaseStatus { get; set; }

        [JsonProperty(PropertyName = "marketingplotnumber")]
        public string MarketingPlotNumber { get; set; }

        [JsonProperty(PropertyName = "developmentid")]
        public Guid? DevelopmentId { get; set; }

        [JsonProperty(PropertyName = "contractsalesprice")]
        public string ContractSalesPrice { get; set; }
        
        public string LanguageCode { get; set; }

        public bool Action { get; set; }
        public bool LivingGuide { get; set; }
        public bool BuyingGuide { get; set; }
        public bool Upgrades { get; set; }
        public bool OptionsAndChoices { get; set; }
        public bool FillingCabinet { get; set; }

        [JsonProperty(PropertyName = "userrole")]
        public string UserRole { get; set; }

        [JsonProperty(PropertyName = "IsPurchaser")]
        public bool IsPurchaser { get; set; }
    }
}