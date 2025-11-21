using Sitecore.Data;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentItem
    {
        public ID DevelopmentId { get; set; }
        public string DevelopmentStatus { get; set; }
        public string DevelopmentCity { get; set; }
        public string DevelopmentCounty { get; set; }
        public string DevelopmentName { get; set; }
        public string DevelopmentTitle { get; set; } = String.Empty;
        public string DevelopmentAddress { get; set; }
        public string DevelopmentPhoneNumber { get; set; }
        public string DevelopmentUrl { get; set; }
        public string DynamicsDevelopmentId { set; get; }
        public DateTime? UpdateDate { get; set; }
        public bool HelpToBuy { get; set; }
    }
}