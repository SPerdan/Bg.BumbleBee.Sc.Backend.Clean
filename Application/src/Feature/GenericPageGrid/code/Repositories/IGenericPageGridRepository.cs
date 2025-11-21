using BG.Feature.GenericPageGrid.Model;
using Sitecore.Data.Items;

namespace BG.Feature.GenericPageGrid.Repositories
{
    public interface IGenericPageGridRepository
    {
        Item GetGridSource();
        GenericPageGridItem GetGridItem(GenericGridPageSearchResultItem searchResult);
    }
}
