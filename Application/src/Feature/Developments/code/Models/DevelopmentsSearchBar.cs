using Sitecore.Data.Items;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsSearchBar
    {
        public Item SearchBarItem { get; set; }

        public Item SearchResultsItem { get; set; }

        public IEnumerable<Item> Bedrooms { get; set; }

        public IEnumerable<Item> Prices { get; set; }

        public IEnumerable<Item> PropertyTypes { get; set; }

        [DisplayName("selectedPrice")]
        public string SelectedPrice { get; set; }

        [DisplayName("selectedPropertyType")]
        public string SelectedPropertyType { get; set; }

        [DisplayName("selectedNoOfBedrooms")]
        public string SelectedNoOfBedrooms { get; set; }

        [DisplayName("selectedLocation")]
        public string SelectedLocation { get; set; }

        [DisplayName("longitude")]
        public decimal Longitude { get; set; }

        [DisplayName("latitude")]
        public decimal Latitude { get; set; }

        [DisplayName("boundaryEntityType")]
        public string BoundaryEntityType { get; set; }

        public string NoOfSearchResultsMessage { get; set; }

        public string OneDevelopmentWithPropertiesResultMessage { get; set; }

        public string OneDevelopmentWithOnePropertyResultMessage { get; set; }

        public string EmptySearchResultsMessage { get; set; }

        public bool IsMegaMenu { get; set; }

    }
}