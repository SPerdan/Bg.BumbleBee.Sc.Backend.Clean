using BG.Feature.Developments.Models;

namespace BG.Feature.Developments.Services
{
    public interface IDevelopmentLogoService
    {
        DevelopmentLogo GetLogo(string developmentId);
    }
}
