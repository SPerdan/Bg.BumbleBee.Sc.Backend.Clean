using BG.Feature.NewsAndInsights.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data.Fields;

namespace BG.Feature.NewsAndInsights.Repositories
{
    public class BlogRepository : IBlogRepository
    {
        private IDictionaryExtensions _dictionaryExtensions { get; }
        private IMediaItemExtensions _mediaItemExtensions { get; }

        public BlogRepository(IDictionaryExtensions dictionaryExtensions, IMediaItemExtensions mediaItemExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
            _mediaItemExtensions = mediaItemExtensions;
        }

        public NewsItem GetBlogItem(INewsSearchResultItem result)
        {
            var currentItem = result?.GetItem();

            if (currentItem == null)
            {
                return null;
            }

            var dateTimeStruct = DateUtil.ToServerTime(result.UpdatedDate);

            var newsItem = new NewsItem
            {
                Id = currentItem.ID,
                Title = currentItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value,
                Date = dateTimeStruct.ToString(DatetimeHelper.GetLongSuffixedDateFormat(dateTimeStruct)),
                DateTime = dateTimeStruct,
                Description = currentItem.Fields[Foundation.BaseTemplates.Templates.Base.ShortDescription].Value,
                ImageUrl = _mediaItemExtensions.GetImageUrl(currentItem, Foundation.BaseTemplates.Templates.Base.SingleImage),
                ContentType = _dictionaryExtensions.Dictionary("/NewsAndinsights/NewsCategory/Blog", "Blog"),
                LinkText = _dictionaryExtensions.Dictionary("/ReadMore", "Read More"),
                LinkHref = currentItem.Url().Replace(" ", "-"),
                LinkTooltip = $"{_dictionaryExtensions.Dictionary("/ReadMoreAbout", "Read more about")}{currentItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value}",
                IsPinned = ((CheckboxField)currentItem.Fields[Templates.BlogPage.Fields.IsPinned]).Checked,
                TemplateId = Templates.BlogPage.ID
            };

            return newsItem;
        }
    }
}