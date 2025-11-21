using BG.Feature.Developments.Models;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IRecentlyViewedDevelopmentsService
    {
        IEnumerable<DevelopmentBaseData> GetRecentlyViewDevelopments();
    }
}
