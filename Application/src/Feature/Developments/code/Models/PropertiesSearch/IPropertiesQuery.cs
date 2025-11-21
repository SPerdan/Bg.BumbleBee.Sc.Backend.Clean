using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;
using System;
using System.Collections.Generic;

namespace BG.Feature.Developments.Models.PropertiesSearch
{
    public interface IPropertiesQuery : IQuery
    {
        string DevelopmentId { get; set; }
        string PhaseId { get; set; }
        string SelectedPrice { get; set; }
        string SelectedNoOfBedrooms { get; set; }
        string SelectedPropertyType { get; set; }

        ID ItemId { get; set; }
        IEnumerable<string> PropertiesIds { get; set; }
        bool? IsReleaseToInternet { get; set; }
        DateTime? ReleaseToInternetDate { get; set; }
        bool? HasShowPrice { get; set; }
        bool? ExcludeReserved { get; set; }
        bool? ExcludeNotCompleted { get; set; }
        bool Count { get; set; }
        string HelpToBuy { get; set; }
        string PropertyStatus { get; set; }
        bool PropertyHasPrice { get; set; }
    }
}