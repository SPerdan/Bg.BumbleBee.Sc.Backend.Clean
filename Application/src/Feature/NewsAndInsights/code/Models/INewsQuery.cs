using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Feature.NewsAndInsights.Models
{
    public interface INewsQuery : IQuery
    {
        string SelectedNews { get; set; }

        ID InspirationDevelopment { get; set; }

        string SelectedCategory { get; set; }

        string SelectedType { get; set; }

        ID CurrentNewsId { get; set; }

        bool CurrentItemHasCategories { get; set; }

        IEnumerable<ID> CurrentItemSelectedCategories { get; set; }

        IEnumerable<ID> CurrentItemSelectedDevelopments { get; set; }

        IEnumerable<ID> CurrentItemSelectedBrands { get; set; }

        IEnumerable<ID> AlreadySearchedNews { get; set; }

        ID CurrentDevelopmentId { get; set; }
    }
}