using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class Strapline
    {
        public string Title { get; set; }
        public string Text { get; set; }
        public string EmptyComponentMessage { get; set; }
    }
}