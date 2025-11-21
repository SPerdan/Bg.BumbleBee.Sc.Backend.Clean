using BG.Feature.Awards.Models;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Awards.Repositories
{
    public interface IAwardsRepository
    {
        IEnumerable<AwardYear> GetAwardsYears();

        Item GetAwardsYearsFolder(string path);

        AwardItem GetAwardItem(AwardsSearchResultItem awardResult);
    }
}
