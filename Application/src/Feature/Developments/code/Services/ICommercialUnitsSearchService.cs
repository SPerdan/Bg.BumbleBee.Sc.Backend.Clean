using BG.Feature.Developments.Models.DevelopmentsSearch;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface ICommercialUnitsSearchService
    {
        IEnumerable<CommercialUnitItem> SearchCommercialUnits(ICommercialUnitsQuery query);
    }
}