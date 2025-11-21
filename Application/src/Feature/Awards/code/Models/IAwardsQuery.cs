using BG.Foundation.AzureSearch.Models.AzureSearch;

namespace BG.Feature.Awards.Models
{
    public interface IAwardsQuery : IQuery
    {
        int AwardYear { get; set; }
    }
}
