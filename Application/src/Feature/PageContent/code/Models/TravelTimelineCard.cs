using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class TravelTimelineCard
    {
        public string LandmarkTitle { get; set; }
        public string Distance { get; set; }
        public string Measure { get; set; }
        public IEnumerable<TravelTypeTimePeriod> ListTravelMethodsTimes { get; set; }
    }
}