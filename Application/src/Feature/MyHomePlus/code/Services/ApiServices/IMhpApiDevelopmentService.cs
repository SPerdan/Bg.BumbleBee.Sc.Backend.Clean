using BG.Feature.MyHomePlus.Models.ApiModels;

namespace BG.Feature.MyHomePlus.Services.ApiServices
{
    public interface IMhpApiDevelopmentService
    {
        DevelopmentApiModel GetDevelopmentModel(string siteCode);
    }
}