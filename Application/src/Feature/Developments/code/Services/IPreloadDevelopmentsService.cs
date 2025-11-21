
namespace BG.Feature.Developments.Services
{
    public interface IPreloadDevelopmentsService
    {
        string GetPreloadCountyDevelopments(int preloadDevelopmentsCount, string currentPageItemName);

        string GetPreloadCityDevelopments(int preloadDevelopmentsCount, string currentPageItemName);

        string GetPreloadCommercialDevelopments(int preloadDevelopmentsCount);

        string GetPreloadDevelopmentsFiltered(int preloadDevelopmentsCount, string currentPageItemName);
    }
}
