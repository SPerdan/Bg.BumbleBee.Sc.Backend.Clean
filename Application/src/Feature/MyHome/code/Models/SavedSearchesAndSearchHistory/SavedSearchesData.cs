using BG.Foundation.JsonResults.Models.TableConfigurations;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory
{
    [ExcludeFromCodeCoverage]
    public class SavedSearchesData : TableFieldsData
    {
        public TableActionsData Actions { get; set; }
    }
}