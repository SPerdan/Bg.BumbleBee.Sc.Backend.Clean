using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;
using System;
using System.Collections.Generic;

namespace BG.Feature.Developments.Models.DevelopmentsSearch
{
    public interface IDevelopmentsQuery : IQuery
    {
        DateTime? UpdateDate { get; set; }
        ID DevelopmentId { get; set; }
        List<ID> DevelopmentIds { get; set; }
        IEnumerable<string> DynamicsDevelopmentIds { get; set; }
        IEnumerable<string> DevelopmentStatuses { get; set; }
        string DevelopmentCities { get; set; }
        string DevelopmentCounties { get; set; }
        bool? ExcludeCompleted { get; set; }
        bool HelpToBuy { get; set; }
    }
}