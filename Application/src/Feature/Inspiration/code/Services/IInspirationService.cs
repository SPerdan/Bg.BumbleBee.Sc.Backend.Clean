using BG.Feature.Inspiration.Models;
using Sitecore.ContentSearch.Linq;
using System.Collections.Generic;

namespace BG.Feature.Inspiration.Services
{
    public interface IInspirationService
    {
        string GetDefaultSelectedDevelopment(string path);

        List<InspirationFilter> GetFullDevelopmentsFilter();

        InspirationFilters PopulateFilters(IInspirationQuery query, FacetResults facets);

        InspirationResults SearchInspiration(IInspirationQuery query);
    }
}