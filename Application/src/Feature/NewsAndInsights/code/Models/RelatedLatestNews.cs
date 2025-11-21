using Sitecore.Data;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class RelatedLatestNews
    {
        public ID CurrentNewsId { get; set; }
        public IList<ID> SelectedCategories { get; set; }
        public IEnumerable<ID> SelectedDevelopments { get; set; }
        public IEnumerable<ID> SelectedBrands { get; set; }
    }
}