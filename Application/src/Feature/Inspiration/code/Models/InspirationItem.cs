using System.Diagnostics.CodeAnalysis;
using Sitecore.Data;

namespace BG.Feature.Inspiration.Models
{
    [ExcludeFromCodeCoverage]
    public class InspirationItem
    {
        public ID Id { get; set; }

        public string Title { get; set; }

        public string ImageUrl { get; set; }

        public string Date { get; set; }

        public string Description { get; set; }

        public string LinkText { get; set; }

        public string LinkHref { get; set; }

        public string LinkTooltip { get; set; }
    }
}