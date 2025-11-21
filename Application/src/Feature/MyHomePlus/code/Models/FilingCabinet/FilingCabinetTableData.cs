using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.FilingCabinet
{
    [ExcludeFromCodeCoverage]
    public class FilingCabinetTableData : AdminPlusStatus
    {
        public ITableData<FilingCabinetData> FilingCabinetData { get; set; }
    }
}