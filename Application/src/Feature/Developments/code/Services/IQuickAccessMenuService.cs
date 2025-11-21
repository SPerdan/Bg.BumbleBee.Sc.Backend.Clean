using BG.Feature.Developments.Models;

namespace BG.Feature.Developments.Services
{
    public interface IQuickAccessMenuService
    {
        QuickAccessMenu GetDevelopmentsCurrentData(string propertyId);
    }
}
