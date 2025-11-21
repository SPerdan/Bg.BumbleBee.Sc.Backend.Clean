using BG.Foundation.BumbleBeeScSettings.Repositories;
using Sitecore.Data.Items;

namespace BG.Feature.MyHomePlus
{
    public static class Helper
    {
        public static Item GetRelatedDynamicsItem(Item dataSourcePage)
        {
            IBaseSitecoreRepository baseRepository = new BaseSitecoreRepository();
            return baseRepository.GetDropLinkItem(dataSourcePage,
                Foundation.BaseTemplates.Templates.MyHomePlusDevelopmentPage.Fields.DynamicsDevelopmentFieldId);
        }
    }
}