using BG.Feature.Awards.Models;

namespace BG.Feature.Awards.Services
{
    public interface IAwardsSearchService
    {
        AwardsResults SearchAwards(IAwardsQuery query);
    }
}
