using BG.Feature.Developments.Models.DevelopmentsSearch;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IDevelopmentsSearchService
    {
        IEnumerable<DevelopmentItem> SearchDevelopments(IDevelopmentsQuery query, bool log = false);
        IEnumerable<DevelopmentItem> SearchDevelopmentsFiltered(IDevelopmentsQuery query, IDevelopmentsService developmentsService, bool availabilityFilter, bool priceRangeFilter);
        bool SearchDevelopmentsFiltered(ID developmentId, IDevelopmentsService developmentsService, bool hasAvailable, bool hasPrice);
        DevelopmentItem SearchDevelopment(IDevelopmentsQuery query);
    }
}