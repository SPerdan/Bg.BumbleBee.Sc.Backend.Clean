using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyTradingStandardsInformation
    {
        public int? TSPropertyECT { get; set; }
        public int? TSPropertyPotentialECT { get; set; }
        public PropertyEnergyEfficiencyRating TSPropertyEERPresentation { get; set; }
        public string TSTenure { get; set; }
        public string TSPeppercorn { get; set; }
        public string TSGroundRentPaidFrequency { get; set; }
        public string TSGroundRentReviewPeriod { get; set; }
        public string TSServiceChargePaidFrequency { get; set; }
        public string TSServiceChargeReviewPeriod { get; set; }
        public string TSAdditionalLiabilities { get; set; }
        public string TSBetweenUnitHolders { get; set; }
        public string TSBetweenUnitHoldersCommonholdAssociation { get; set; }
        public string TSCouncil { get; set; }
        public string TSCouncilTaxBand { get; set; }
        public double? TSGroundRent { get; set; }
        public double? TSServiceChargeRate { get; set; }
        public double? TSServiceChargeTotalAmount { get; set; }
        public int? TSLeaseLength { get; set; }
        public double? TSShareBeingSold { get; set; }
        public PropertyTradingStandardsDataSections TSPresentationSections { get; set; }
    }
}