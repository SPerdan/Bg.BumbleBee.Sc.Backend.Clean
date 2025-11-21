using BG.Feature.Navigation.Models.MhpPropertiesSearch;
using Sitecore.Data.Items;

namespace BG.Feature.Navigation.Services
{
    public interface IMyHomePlusPropertySearchService
    {
        Item SearchProperty(IMhpPropertySearchQuery query);
    }
}
