using System;
using System.Diagnostics.CodeAnalysis;
using Sitecore.Data;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class NewsItem
    {
        public ID Id { get; set; }

        public string Title { get; set; }

        public string ImageUrl { get; set; }

        public string Date { get; set; }

        public DateTime DateTime { get; set; }

        public string Description { get; set; }

        public string ContentType { get; set; }

        public string LinkText { get; set; }

        public string LinkHref { get; set; }

        public string LinkTooltip { get; set; }

        public bool IsPinned { get; set; }

        public ID TemplateId { get; set; }
    }
}