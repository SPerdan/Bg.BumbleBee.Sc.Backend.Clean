using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Foundation.Common.Repositories
{
    public interface IPropertiesCommonRepository
    {
        List<Item> GetPropertyHeader(Item page, bool log = false);
        List<Item> GetPortalFeedPropertyHeader(Item page);
        List<Item> GetPersonalizedCarouselImageSlides(Item page);
        Item GetPersonalizedVideo(Item page);
    }
}
