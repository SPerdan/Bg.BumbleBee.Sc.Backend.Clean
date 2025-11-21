using Sitecore.Data;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class NewsQuery : INewsQuery
    {
        public int Page { get; set; } = 1;

        public int NoOfResults { get; set; }

        public string QueryText { get; set; }

        public string SelectedNews { get; set; }

        public ID InspirationDevelopment { get; set; }

        public string SelectedCategory { get; set; }

        public string SelectedType { get; set; }

        public ID CurrentNewsId { get; set; }

        public bool CurrentItemHasCategories { get; set; }

        public IEnumerable<ID> CurrentItemSelectedCategories { get; set; }

        public IEnumerable<ID> CurrentItemSelectedDevelopments { get; set; }

        public IEnumerable<ID> CurrentItemSelectedBrands { get; set; }
        public IEnumerable<ID> AlreadySearchedNews { get; set; }

        public ID CurrentDevelopmentId { get; set; }

        public NewsQuery()
        {
            CurrentItemSelectedCategories = new List<ID>();
            CurrentItemSelectedDevelopments = new List<ID>();
            CurrentItemSelectedBrands = new List<ID>();
            AlreadySearchedNews = new List<ID>();
        }
    }
}