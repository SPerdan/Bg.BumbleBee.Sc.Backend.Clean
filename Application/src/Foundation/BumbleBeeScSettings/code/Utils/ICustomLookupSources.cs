using Sitecore.Data.Items;

namespace BG.Foundation.BumbleBeeScSettings.Utils
{
    public interface ICustomLookupSources
    {
        Item GetItem(Item currentItem, string source);
    }
}
