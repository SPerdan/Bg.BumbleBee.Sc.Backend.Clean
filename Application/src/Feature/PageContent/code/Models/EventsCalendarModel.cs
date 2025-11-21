using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class EventsCalendarModel
    {
        public IEnumerable<EventCalendarModel> CalendarEvents { get; set; } = new List<EventCalendarModel>();
    }
}