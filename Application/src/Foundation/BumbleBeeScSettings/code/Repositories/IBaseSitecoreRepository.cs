using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Layouts;
using System.Collections.Generic;

namespace BG.Foundation.BumbleBeeScSettings.Repositories
{
    public interface IBaseSitecoreRepository
    {
        Database Database { get; set; }

        Item GetItem(string itemPath);
        Item GetItem(ID itemId);
        TemplateItem GetTemplate(ID templateId);
        IEnumerable<Item> GetTemplateReferralItems(string templateId);
        IEnumerable<RenderingReference> GetRenderings(Item item);
        RenderingReference GetItemRendering(Item item, ID renderingId);
        IEnumerable<Item> GetItemsByRendering(RenderingReference renderingReference, ID multiListFieldId);
        IEnumerable<RenderingReference> GetItemRenderingsByPlaceholder(Item item, string placeholderKey);
        Item GetDropLinkItem(Item item, ID field);
        string GetCurrentRenderingDataSourceId();
        Item GetItemByField(string path, string fieldName, string fieldValue);
    }
}