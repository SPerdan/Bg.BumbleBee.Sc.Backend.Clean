using BG.Foundation.BumbleBeeScSettings.Services;
using BG.Foundation.ContentImport.Models;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Linq;

namespace BG.Foundation.ContentImport.Services
{
    public class PropertyDataService : ItemDataService<PropertyItem>
    {
        public override ID BaseTemplate => Templates.PropertyPage.Id;

        public Item GetItemByField(string parentItemPath, ID templateId, string fieldName, string fieldValue)
        {
            var query = string.Format(Constants.QueryTemplates.GetItemByFieldValueQuery,
                    parentItemPath.EscapeItemNamesWithDashes(), templateId.ToString(), fieldName, fieldValue);

            return Sitecore.Context.Database.SelectItems(query).FirstOrDefault();
        }

        public Item GetItemByName(string rootPath, ID templateId, string name)
        {
            var query = string.Format(Constants.QueryTemplates.GetItemByNameValueQuery,
                rootPath.EscapeItemNamesWithDashes(),
                templateId,
                name);

            return Sitecore.Context.Database.SelectItems(query).FirstOrDefault();
        }
    }
}