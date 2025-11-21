using BG.Foundation.JsonResults.Models.TableConfigurations;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory
{
    [ExcludeFromCodeCoverage]
    public class SavedSearchesAlerts
    {
        public TableActionData AlertActionData { get; set; }
        public bool IsAlert { get; set; }
    }
}