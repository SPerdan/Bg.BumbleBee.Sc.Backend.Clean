using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sitecore.Data.Items;
using Sitecore.DataExchange.Local.Extensions;
using Sitecore.DataExchange.Local.Repositories;
using Sitecore.DataExchange.Repositories;
using Sitecore.Services.Core.Model;

namespace BG.Foundation.DataExchange.ItemRepository
{
    public class InProcItemModelRepositoryEx: InProcItemModelRepository
    {
        public override List<ItemModel> ConvertResults(Item[] items, IEnumerable<SearchFilter> searchFilters)
        {
            List<ItemModel> itemModelList = new List<ItemModel>();
            if (this.IsRunInCloud())
            {
                SetListOfItemModelWhenIsRunInCloud(items, searchFilters, itemModelList);                
            }
            else
            {
                foreach (Item obj in items)
                {
                    ItemModel itemModel = obj.GetItemModel();
                    if (itemModel != null)
                        itemModelList.Add(itemModel);
                }
            }
            return itemModelList;
        }

        private void SetListOfItemModelWhenIsRunInCloud(Item[] items, IEnumerable<SearchFilter> searchFilters, List<ItemModel> itemModelList)
        {
            var filterToCheck = searchFilters.Where(f => f.FieldName != "TemplateID").ToList();
            foreach (Item obj in items)
            {
                bool flag = true;
                foreach (SearchFilter searchFilter in filterToCheck)
                {
                    if (obj?[searchFilter.FieldName] == null || obj[searchFilter.FieldName] != searchFilter.Value)
                        flag = false;
                }
                if (flag)
                {
                    ItemModel itemModel = obj.GetItemModel();
                    if (itemModel != null)
                        itemModelList.Add(itemModel);
                }
            }
        }
    }
}