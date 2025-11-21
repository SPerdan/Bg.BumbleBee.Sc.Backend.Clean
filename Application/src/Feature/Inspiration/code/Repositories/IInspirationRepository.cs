using BG.Feature.Inspiration.Models;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Feature.Inspiration.Repositories
{
    public interface IInspirationRepository
    {
        InspirationFilters GetAllFilters();

        List<InspirationFilter> GetFilters(string settingName, ID fieldId);

        Dictionary<string, List<InspirationFilter>> GetFullCategoriesFilter();

        InspirationFilter GetInspirationFilter(ID filterId);

        InspirationFilters GetInspirationFiltersTopMenuItems();

        InspirationItem GetInspirationItem(IInspirationSearchResultItem inspirationResult);

        Dictionary<string, List<InspirationFilter>> GetRefinedCategoriesFilter(FacetCategory category);

        string GetSelectedDevelopment(string path);
    }
}