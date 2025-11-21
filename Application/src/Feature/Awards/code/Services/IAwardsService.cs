using BG.Feature.Awards.Models;
using System.Collections.Generic;

namespace BG.Feature.Awards.Services
{
    public interface IAwardsService
    {
        IEnumerable<AwardYear> GetAwardsYears();
    }
}
