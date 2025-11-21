using BG.Feature.Awards.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Awards.Repositories
{
    public class AwardsRepository : IAwardsRepository
    {
        public readonly string AwardsYearsFolderPath = "/Home/SiteSettings/AwardsYears";

        public IEnumerable<AwardYear> GetAwardsYears()
        {
            var awardYearsFolder = GetAwardsYearsFolder(AwardsYearsFolderPath);

            var awardYearsList = new List<AwardYear>();

            if (awardYearsFolder == null)
            {
                return awardYearsList;
            }

            var awardsYears = awardYearsFolder.GetChildren().Where(x => x.TemplateID == Templates.AwardYear.ID).ToList();

            if (!awardsYears.Any())
            {
                return awardYearsList;
            }

            foreach (var year in awardsYears.Where(x => !string.IsNullOrWhiteSpace(x.Fields[Templates.AwardYear.Fields.Value].Value)))
            {
                awardYearsList.Add(new AwardYear() { YearValue = year.Fields[Templates.AwardYear.Fields.Value].Value });
            }

            return awardYearsList;
        }

        public Item GetAwardsYearsFolder(string path)
        {
            return ItemExtensions.GetItemByPath(path);
        }

        public AwardItem GetAwardItem(AwardsSearchResultItem awardResult)
        {
            var currentItem = awardResult?.GetItem();

            if (currentItem == null)
            {
                return null;
            }

            return new AwardItem
            {
                Title = currentItem.Fields[Templates.Award.Fields.AwardTitle]?.Value,
                Date = awardResult.AwardDate.ToString(DatetimeHelper.GetLongSuffixedDateFormat(awardResult.AwardDate)),
                Description = currentItem.Fields[Templates.Award.Fields.AwardContentText].Value.ExpandDynamicLinks(),
                ImageUrl = GetImageUrl(currentItem)
            };

        }

        public string GetImageUrl(Item currentItem)
        {
            ImageField image = currentItem.Fields[Templates.Award.Fields.AwardImage];

            if (image?.MediaItem != null)
            {
                return MediaItemHelper.GetMediaUrl(image.MediaItem);
            }

            return string.Empty;
        }
    }
}