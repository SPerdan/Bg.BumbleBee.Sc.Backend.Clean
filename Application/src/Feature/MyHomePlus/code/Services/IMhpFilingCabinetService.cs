using BG.Feature.MyHomePlus.Models.FilingCabinet;

namespace BG.Feature.MyHomePlus.Services
{
    public interface IMhpFilingCabinetService
    {
        FilingCabinet GetTabInfo();
        FilingCabinetTableData GetFilingCabinetData(string categoryType, int noOfItemsPerPage, string siteCode, string plotCode);
    }
}
