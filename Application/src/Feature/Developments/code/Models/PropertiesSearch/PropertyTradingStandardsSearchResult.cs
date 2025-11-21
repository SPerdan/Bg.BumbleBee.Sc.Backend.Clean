using BG.Feature.Developments.Models.DevelopmentsSearch;
using Sitecore.ContentSearch;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertyTradingStandardsSearchResult : BaseSearchResultItem
    {
        [IndexField(Constants.IndexFields.TSAdditionalLiabilities)]
        public string TSAdditionalLiabilities { get; set; }

        [IndexField(Constants.IndexFields.TSBetweenUnitHolders)]
        public string TSBetweenUnitHolders { get; set; }

        [IndexField(Constants.IndexFields.TSBetweenUnitHoldersCommonholdAssociation)]
        public string TSBetweenUnitHoldersCommonholdAssociation { get; set; }

        [IndexField(Constants.IndexFields.TSCouncil)]
        public string TSCouncil { get; set; }

        [IndexField(Constants.IndexFields.TSCouncilTaxBand)]
        public string TSCouncilTaxBand { get; set; }

        [IndexField(Constants.IndexFields.TSGroundRent)]
        public double? TSGroundRent { get; set; }

        [IndexField(Constants.IndexFields.TSGroundRentPaidFrequency)]
        public string TSGroundRentPaidFrequency { get; set; }

        [IndexField(Constants.IndexFields.TSGroundRentReviewPeriod)]
        public string TSGroundRentReviewPeriod { get; set; }

        [IndexField(Constants.IndexFields.TSLeaseLength)]
        public int? TSLeaseLength { get; set; }

        [IndexField(Constants.IndexFields.TSPeppercorn)]
        public string TSPeppercorn { get; set; }

        [IndexField(Constants.IndexFields.TSPropertyECT)]
        public int? TSPropertyECT { get; set; }

        [IndexField(Constants.IndexFields.TSPropertyPotentialECT)]
        public int? TSPropertyPotentialECT { get; set; }

        [IndexField(Constants.IndexFields.TSServiceChargePaidFrequency)]
        public string TSServiceChargePaidFrequency { get; set; }

        [IndexField(Constants.IndexFields.TSServiceChargeRate)]
        public double? TSServiceChargeRate { get; set; }

        [IndexField(Constants.IndexFields.TSServiceChargeReviewPeriod)]
        public string TSServiceChargeReviewPeriod { get; set; }

        [IndexField(Constants.IndexFields.TSServiceChargeTotalAmount)]
        public double? TSServiceChargeTotalAmount { get; set; }

        [IndexField(Constants.IndexFields.TSShareBeingSold)]
        public double? TSShareBeingSold { get; set; }

        [IndexField(Constants.IndexFields.TSTenure)]
        public string TSTenure { get; set; }
    }
}