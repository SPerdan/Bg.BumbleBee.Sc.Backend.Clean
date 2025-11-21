using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;

namespace BG.Feature.GenericPageGrid.Model
{
    public interface IGenericPageGridQuery : IQuery
    {
        ID SourceItemID { get; set; }
    }
}
