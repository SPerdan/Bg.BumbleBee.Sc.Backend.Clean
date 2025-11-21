using Sitecore.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertiesQuery : IPropertiesQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public string DevelopmentId { get; set; }
        public string PhaseId { get; set; }
        public string SelectedPrice { get; set; }
        public string SelectedNoOfBedrooms { get; set; }
        public string SelectedPropertyType { get; set; }
        public ID ItemId { get; set; }
        public IEnumerable<string> PropertiesIds { get; set; }
        public bool? IsReleaseToInternet { get; set; }
        public DateTime? ReleaseToInternetDate { get; set; } = null;
        public bool? HasShowPrice { get; set; }
        public bool? ExcludeReserved { get; set; }
        public bool? ExcludeNotCompleted { get; set; }
        public bool Count { get; set; }
        public string HelpToBuy { get; set; }
        public string PropertyStatus { get; set; }
        public bool PropertyHasPrice { get; set; }

        public PropertiesQuery()
        {
            ItemId = ID.Null;
            PropertiesIds = new List<string>();
            Count = false;
        }
    }
}