using BG.Feature.GenericPageGrid.Model;
using Sitecore.Data.Items;

namespace BG.Feature.GenericPageGrid.Services
{
    public interface IGenericPageGridService
    {
        GenericPageGridResults SearchGridItems(IGenericPageGridQuery query);
        Item GetGridSource();
    }
}
