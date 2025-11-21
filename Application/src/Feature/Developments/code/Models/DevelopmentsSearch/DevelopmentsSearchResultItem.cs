using Sitecore.ContentSearch;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsSearchResultItem : BaseSearchResultItem
    {
        [IndexField(Constants.IndexFields.Name)]
        public string DevelopmentName { get; set; }

        [IndexField(Constants.IndexFields.Status)]
        public string DevelopmentStatus { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentCity)]
        public string DevelopmentCity { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentCityRaw)]
        public string DevelopmentCityRaw { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentCounty)]
        public string DevelopmentCounty { get; set; }

        [IndexField(Constants.IndexFields.DynamicsDevelopmentId)]
        public string DynamicsDevelopmentId { get; set; }

        [IndexField(Constants.IndexFields.Address)]
        public string DevelopmentAddress { get; set; }

        [IndexField(Constants.IndexFields.PhoneNumber)]
        public string DevelopmentPhoneNumber { get; set; }

        [IndexField(Constants.IndexFields.Url)]
        public string DevelopmentUrl { get; set; }

        [IndexField(Constants.IndexFields.UpdateDate)]
        public DateTime UpdateDate { get; set; }
        [IndexField(Constants.IndexFields.DevelopmentHelpToBuy)]
        public bool HelpToBuy { get; set; }
    }
}