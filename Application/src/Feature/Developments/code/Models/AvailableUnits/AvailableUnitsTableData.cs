using BG.Foundation.JsonResults.Models.TableConfigurations;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.AvailableUnits
{
    [ExcludeFromCodeCoverage]
    public class AvailableUnitsTableData : TableData<TableFieldsData>
    {
        public IEnumerable<AvailableUnitsKey> Legend { get; set; }
    }
}