using Sitecore.Data;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration.Models
{
    [ExcludeFromCodeCoverage]
    public class InspirationQuery : IInspirationQuery
    {
        public int Page { get; set; } = 1;

        public int NoOfResults { get; set; }

        public int NoOfItemsPerPage { get; set; }

        public string QueryText { get; set; }

        public string SelectedDevelopment { get; set; }

        public string SelectedCategory { get; set; }

        public ID CurrentArticleId { get; set; }

        public bool CurrentArticleHasCategories { get; set; }

        public IEnumerable<ID> CurrentArticleSelectedDevelopments { get; set; }

        public IEnumerable<ID> CurrentArticleSelectedCategories { get; set; }

        public IEnumerable<ID> AlreadySearchedArticles { get; set; }

        public InspirationQuery()
        {
            CurrentArticleSelectedCategories = new List<ID>();
            CurrentArticleSelectedDevelopments = new List<ID>();
            AlreadySearchedArticles = new List<ID>();
        }
    }
}