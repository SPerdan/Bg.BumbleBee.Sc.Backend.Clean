using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.PortalFeed.Models;
using BG.Project.BGWebsite.PortalFeed.Models;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Project.BGWebsite.PortalFeed.Services
{
    public interface IPortalFeedMediaService
    {
        IEnumerable<PortalFeedMedia> GetPropertyMediaItems(Item developmentItem, PropertyItem propertyItem, ref List<PortalFeedMedia> mediaItems, MediaItem developmentHeader);
        IEnumerable<PortalFeedMedia> GetDevelopmentMediaItems(Item developmentItem, PortalFeedBuilderSettings portalFeedBuilderSettings, ref List<PortalFeedMedia> mediaItems, out MediaItem developmentHeader);
    }
}
