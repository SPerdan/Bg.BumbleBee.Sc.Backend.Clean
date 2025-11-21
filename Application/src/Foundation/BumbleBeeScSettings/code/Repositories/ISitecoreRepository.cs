using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Globalization;

namespace BG.Foundation.BumbleBeeScSettings.Repositories
{
    public interface ISitecoreRepository
    {
        Item CreateItem(BaseItemModel item, Language language);

        Item CreateItem(string itemName, ID templateId, ID parentItemId, Language language);
    }
}
