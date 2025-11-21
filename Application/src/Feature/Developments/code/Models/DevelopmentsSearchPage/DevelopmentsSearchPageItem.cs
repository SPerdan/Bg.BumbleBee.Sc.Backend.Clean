using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearchPage
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsSearchPageItem
    {
        public ID DevelopmentId { get; set; }
        public DevelopmentCoordinates DevelopmentCoordinates { get; set; }
        public int DevelopmentNoOfProperties { get; set; }
    }
}