using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IAdminPlusGuideService
    {
        AdminPlusGuide GetGuide(string endPoint, AdminPlusGuideParameters guideParameters, string language);
        AdminPlusGuideSection GetGuideSection(string endPoint, AdminPlusGuideParameters guideParameters, string language);
        AdminPlusGuideSubSection GetGuideSubSection(string endPoint, AdminPlusGuideParameters guideParameters, string language);
    }
}
