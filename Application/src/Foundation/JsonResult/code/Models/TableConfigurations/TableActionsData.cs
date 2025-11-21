using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.JsonResults.Models.TableConfigurations
{
    [ExcludeFromCodeCoverage]
    public class TableActionsData
    {
        public TableActionData View { get; set; }
        public TableActionData Delete { get; set; }
    }
}