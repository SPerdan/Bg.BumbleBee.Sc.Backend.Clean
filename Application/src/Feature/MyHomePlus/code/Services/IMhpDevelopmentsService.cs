using BG.Feature.MyHomePlus.Models.Developments;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using Sitecore.Data;
using Sitecore.Data.Items;

namespace BG.Feature.MyHomePlus.Services
{
	public interface IMhpDevelopmentsService
    {
        DevelopmentItem GetDevelopmentById(string developmentId);
        DevelopmentTheme GetDevelopmentTheme(Item item, string siteCode = "");
        DevelopmentLogo GetLogo(Item item, ID imageFieldId);
    }
}