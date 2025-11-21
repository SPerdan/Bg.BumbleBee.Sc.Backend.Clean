using Sitecore.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsQuery : IDevelopmentsQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public Dictionary<string, string[]> Facets { get; set; }
        public int Page { get; set; }
        public ID DevelopmentId { get; set; }
        public List<ID> DevelopmentIds { get; set; }
        public IEnumerable<string> DynamicsDevelopmentIds { get; set; }
        public IEnumerable<string> DevelopmentStatuses { get; set; }
        public string DevelopmentCities { get; set; }
        public string DevelopmentCounties { get; set; }
        public DateTime? UpdateDate { get; set; }

        public bool? ExcludeCompleted { get; set; }
        public bool HelpToBuy { get; set; }

        public DevelopmentsQuery()
        {
            DevelopmentStatuses = new List<string>();
            DynamicsDevelopmentIds = new List<string>();
            DevelopmentIds = new List<ID>();
            HelpToBuy = false;
        }
    }
}