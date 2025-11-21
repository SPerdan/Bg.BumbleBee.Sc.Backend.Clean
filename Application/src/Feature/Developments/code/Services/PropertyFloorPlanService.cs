using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Utils;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Services
{
    public class PropertyFloorPlanService : IPropertyFloorPlanService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        public PropertyFloorPlanService(IDevelopmentsRepository developmentsRepository)
        {
            _developmentsRepository = developmentsRepository;
        }

        public PropertyFloorPlan GetPropertyFloorPlan(ID propertyId)
        {
            var propertyFloorPlanFolder = _developmentsRepository.GetPropertyFloorPlanMediaFolder(propertyId);

            var propertyFloorPlan = new PropertyFloorPlan { PropertyFloorPlanItems = new List<PropertyFloorPlanItem>() };

            if (propertyFloorPlanFolder == null || !propertyFloorPlanFolder.GetChildren().Any())
            {
                return propertyFloorPlan;
            }

            propertyFloorPlan.PropertyFloorPlanItems = GetPropertyFloorPlanItem(propertyFloorPlanFolder).OrderBy(x => x.ItemPosition).ToList();

            var dataSourceComponentId = _developmentsRepository.GetCurrentRenderingDataSourceId();
            if (string.IsNullOrWhiteSpace(dataSourceComponentId))
            {
                return propertyFloorPlan;
            }
            var dataSourceComponent = _developmentsRepository.GetItem(dataSourceComponentId);
            propertyFloorPlan.DataSourceItem = dataSourceComponent;

            return propertyFloorPlan;
        }

        public IEnumerable<MediaItem> GetPropertyFloorPlanImages(ID propertyFloorPlanFolderItemId)
        {
            var propertyFloorPlanFolder = _developmentsRepository.GetPropertyFloorPlanMediaFolder(propertyFloorPlanFolderItemId);
            
            if (propertyFloorPlanFolder == null || !propertyFloorPlanFolder.HasChildren)
            {
                return Enumerable.Empty<MediaItem>();
            }

            return propertyFloorPlanFolder.GetChildren().Select(x => (MediaItem)x);
        }

        private static IEnumerable<PropertyFloorPlanItem> GetPropertyFloorPlanItem(Item propertyFloorPlanFolderItem)
        {
            var propertyFloorPlanItems = new List<PropertyFloorPlanItem>();

            foreach (Item propertyFloorPlanImageItem in propertyFloorPlanFolderItem.GetChildren())
            {
                var propertyFloorPlanImageName = propertyFloorPlanImageItem.DisplayName.SplitStringByChar(Foundation.BumbleBeeScSettings.Constants.Separators.Underscore);
                var title = propertyFloorPlanImageName[4].Replace(Foundation.BumbleBeeScSettings.Constants.Separators.Dash,
                    Foundation.BumbleBeeScSettings.Constants.Separators.Space);

                if (propertyFloorPlanImageName.Length >= 4)
                {
                    var propertyFloorPlan = new PropertyFloorPlanItem()
                    {
                        Image = new Image()
                        {
                            Path = MediaItemHelper.GetMediaUrl(propertyFloorPlanImageItem),
                            Alt = title
                        },
                        Title = title,
                        ItemPosition = int.TryParse(propertyFloorPlanImageName[2], out var itemPosition) ? itemPosition : 0
                    };

                    propertyFloorPlanItems.Add(propertyFloorPlan);
                }
            }

            return propertyFloorPlanItems;
        }
    }
}