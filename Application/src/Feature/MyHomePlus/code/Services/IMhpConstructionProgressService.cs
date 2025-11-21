using BG.Feature.MyHomePlus.Models.ConstructionProgress;
using BG.Foundation.JsonResults.Models.TableConfigurations;

namespace BG.Feature.MyHomePlus.Services
{
    public interface IMhpConstructionProgressService
    {
        ConstructionProgressFilters GetFilterValues();

        ITableData<ConstructionProgressArticle> GetArticles(int filterType, string filterValue, int noOfItemsPerPage, string cpId);
    }
}
