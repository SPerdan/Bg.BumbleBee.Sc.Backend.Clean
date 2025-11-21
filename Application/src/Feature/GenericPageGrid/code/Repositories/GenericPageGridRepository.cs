using BG.Feature.GenericPageGrid.Model;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Globalization;

namespace BG.Feature.GenericPageGrid.Repositories
{
    public class GenericPageGridRepository : IGenericPageGridRepository
    {
        private IDictionaryExtensions _dictionaryExtensions { get; }
        public GenericPageGridRepository(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
        }

        public Item GetGridSource()
        {
            try
            {
                var settingsItem = RenderingContext.CurrentOrNull.Rendering.Item;
                if (settingsItem != null)
                {
                    var sourceLink = settingsItem.Fields[Templates.GenericPageGrid.Fields.Source].Value;
                    if (!string.IsNullOrWhiteSpace(sourceLink))
                    {
                        var sourceItem = Context.Database.GetItem(sourceLink);
                        return sourceItem;

                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        public GenericPageGridItem GetGridItem(GenericGridPageSearchResultItem searchResult)
        {
            var currentItem = searchResult?.GetItem();
            if (currentItem != null)
            {
                DateTime dateTimeStruct = DateUtil.ToServerTime(DateTime.Parse(searchResult.UpdatedDate, CultureInfo.InvariantCulture));
                string title = currentItem.Fields[Templates.GenericPageGrid.Fields.Title]?.Value;
                return new GenericPageGridItem()
                {
                    Title = title,
                    Date = dateTimeStruct.ToString(DatetimeHelper.GetLongSuffixedDateFormat(dateTimeStruct)),
                    Description = currentItem.Fields[Templates.GenericPageGrid.Fields.DescriptionText].Value,
                    ImageUrl = GetImageUrl(currentItem),
                    Link = currentItem.Url().Replace(" ", "-"),
                    LinkText = _dictionaryExtensions.Dictionary("/ReadMore", "Read more"),
                    LinkTootltip = string.Format("{0}{1}", _dictionaryExtensions.Dictionary("/ReadMoreAbout", "Read more about"), title)
                };
            }

            return null;
        }

        public string GetImageUrl(Item currentItem)
        {
            ImageField image = currentItem.Fields[Templates.GenericPageGrid.Fields.Image];

            if (image != null && image.MediaItem != null)
            {
                return MediaItemHelper.GetMediaUrl(image.MediaItem);
            }

            return string.Empty;
        }
    }
}