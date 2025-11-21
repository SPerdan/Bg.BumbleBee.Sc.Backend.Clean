using Sitecore.Data.Items;
using System.Collections.Generic;


namespace BG.Feature.PageContent.Services
{
    public interface IImageCarouselService
    {
        IEnumerable<Item> GetImagesCarousel();
    }
}
