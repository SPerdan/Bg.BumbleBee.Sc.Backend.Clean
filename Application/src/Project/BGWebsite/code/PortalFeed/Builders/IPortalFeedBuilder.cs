using BG.Feature.PortalFeed.Models;
using BG.Project.BGWebsite.PortalFeed.Models;
using System.Collections.Generic;

namespace BG.Project.BGWebsite.PortalFeed.Builders
{
    public interface IPortalFeedBuilder
    {
        PortalFeedSource GenerateFeed(PortalFeedBuilderSettings portalFeedBuilderSettings, ref List<PortalFeedMedia> mediaItems);
    }
}