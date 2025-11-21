using BG.Feature.Developments.Models;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IPropertyFloorPlanService
    {
        IEnumerable<MediaItem> GetPropertyFloorPlanImages(ID propertyFloorPlanFolderItemId);
        PropertyFloorPlan GetPropertyFloorPlan(ID propertyId);
    }
}
