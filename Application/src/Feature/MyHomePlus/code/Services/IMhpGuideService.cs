using BG.Feature.MyHomePlus.Models.Guide;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;

namespace BG.Feature.MyHomePlus.Services
{
    public interface IMhpGuideService
    {
        GuideModel GetGuide(string endPoint, AdminPlusGuideParameters guideParameters);
        AdminPlusGuideSection GetGuideSection(string endPoint, AdminPlusGuideParameters guideParameters);
        AdminPlusGuideSubSection GetGuideSubSection(string endPoint, AdminPlusGuideParameters guideParameters);
    }
}
