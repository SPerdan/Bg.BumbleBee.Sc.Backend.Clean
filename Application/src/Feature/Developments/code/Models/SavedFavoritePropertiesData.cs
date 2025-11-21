using BG.Foundation.JsonResults.Models.TableConfigurations;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class SavedFavoritePropertiesData : TableFieldsData
    {
        public TableActionsData Actions { get; set; }
    }
}