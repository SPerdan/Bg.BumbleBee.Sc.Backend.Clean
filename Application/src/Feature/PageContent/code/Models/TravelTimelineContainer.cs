using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class TravelTimelineContainer
    {
        public string TravelTimelineThemeColour { get; set; }
        public IEnumerable<TravelTimelineCard> TravelTimelineCards { get; set; }
    }
}