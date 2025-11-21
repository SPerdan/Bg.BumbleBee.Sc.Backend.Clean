using Sitecore.Data.Items;
using Sitecore.Web.UI.HtmlControls.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace BG.Foundation.BumbleBeeScSettings.Utils
{
    [ExcludeFromCodeCoverage]
    public class CustomLookupSources : ICustomLookupSources
    {
        public Item GetItem(Item currentItem, string source)
        {
            return LookupSources.GetItems(currentItem, source).FirstOrDefault();
        }
    }
}