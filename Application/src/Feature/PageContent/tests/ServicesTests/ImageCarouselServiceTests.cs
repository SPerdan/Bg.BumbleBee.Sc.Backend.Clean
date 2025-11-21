using BG.Feature.PageContent.Services;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class ImageCarouselServiceTests
    {
        [Fact]
        public void GetMultiListItems_Default_ReturnsItem()
        {
            var dbItem = new DbItem("Test Item", ID.NewID);
            var dbItem2 = new DbItem("Test Item2", ID.NewID);
            var db = new Db() { dbItem, dbItem2 };
            var dataSourceItem = db.GetItem(dbItem2.ID);

            var imageCarouselService = new ImageCarouselService();

            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem }))
            {
                // Act
                var result = imageCarouselService.GetImagesCarousel();

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetMultiListItems_Default_ReturnsEmpty()
        {
            var imageCarouselService = new ImageCarouselService();

            // Act
            var result = imageCarouselService.GetImagesCarousel();

            // Assert
            Assert.Empty(result);
        }
    }
}
