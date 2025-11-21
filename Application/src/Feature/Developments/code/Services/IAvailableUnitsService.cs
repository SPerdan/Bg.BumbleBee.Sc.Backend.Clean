using BG.Feature.Developments.Models.AvailableUnits;

namespace BG.Feature.Developments.Services
{
    public interface IAvailableUnitsService
    {
        AvailableUnitsTableData AvailableUnitsTableData(int noOfItemsPerPage, string componentDataSourceId);
    }
}