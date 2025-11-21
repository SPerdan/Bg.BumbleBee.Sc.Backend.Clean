using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Feature.Inspiration.Models
{
    public interface IInspirationQuery : IQuery
    {
        int NoOfItemsPerPage { get; set; }

        string SelectedDevelopment { get; set; }

        string SelectedCategory { get; set; }

        ID CurrentArticleId { get; set; }

        bool CurrentArticleHasCategories { get; set; }

        IEnumerable<ID> CurrentArticleSelectedDevelopments { get; set; }

        IEnumerable<ID> CurrentArticleSelectedCategories { get; set; }

        IEnumerable<ID> AlreadySearchedArticles { get; set; }
    }
}