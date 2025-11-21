using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class EventCalendarModel
    {
        public string Start { get; set; }
        public string End { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
    }
}