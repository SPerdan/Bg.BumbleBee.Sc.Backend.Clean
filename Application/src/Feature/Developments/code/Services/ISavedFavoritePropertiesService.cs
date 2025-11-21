using BG.Feature.Developments.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;

namespace BG.Feature.Developments.Services
{
    public interface ISavedFavoritePropertiesService
    {
        ITableData<SavedFavoritePropertiesData> GetSavedFavoritePropertiesTableData(string type);
        void DeleteFavoriteProperties(string id, string type);
    }
}
