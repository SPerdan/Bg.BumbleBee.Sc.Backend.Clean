using BG.Feature.MyHome.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace BG.Feature.MyHome.Repositories
{
    public class MyHomeRepository : IMyHomeRepository
    {
        public DashboardMenuModel GetDashboardMenu(DashboardMenuModel model)
        {
            var dataSource = ItemExtensions.GetRenderingDataSourceItem();
            var multiListField = dataSource != null ? (MultilistField)dataSource.Fields[Templates.DashboardMenuSettings.Fields.MenuItems] : null;
            model.DashboardItems = multiListField != null ? multiListField.GetItems() : new Item[0];

            if (!model.IsMyHomePlus)
            {
                return model;
            }

            var myHomeItem = ItemExtensions.GetMyHomeItem();
            var helpItemUrl = myHomeItem != null ? myHomeItem.LinkFieldUrl(Foundation.BaseTemplates.Templates.MyHomePage.Fields.HelpLink) : string.Empty;

            model.HelpButtonUrl = string.IsNullOrWhiteSpace(helpItemUrl) ? string.Empty : helpItemUrl;

            return model;
        }
    }
}