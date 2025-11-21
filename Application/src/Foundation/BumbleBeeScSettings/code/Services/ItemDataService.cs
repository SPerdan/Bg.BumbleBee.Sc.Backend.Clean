using System.Linq;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Globalization;

namespace BG.Foundation.BumbleBeeScSettings.Services
{
    public abstract class ItemDataService<T> : SitecoreRepository where T : BaseItemModel
    {
        public abstract ID BaseTemplate { get; }

        public T CreateItem(T model, Language language)
        {
            Item item = null;

            if (!ID.IsNullOrEmpty(model.Id))
            {
                item = Sitecore.Context.Database.GetItem(model.Id, language);
            }

            if (item == null)
            {
                item = base.CreateItem(model, language);
            }

            if (item == null)
            {
                return null;
            }

            if (!item.Versions.GetVersions().Any())
            {
                item = item.Versions.AddVersion();
            }

            using (new Sitecore.SecurityModel.SecurityDisabler())
            {
                item.Editing.BeginEdit();
                item.PopulateFromModel(model);
                item.Editing.EndEdit();
            }

            model.ItemName = item.Name;
            model.Id = item.ID;
            model.ParentId = item.ParentID;

            return model;
        }
    }
}