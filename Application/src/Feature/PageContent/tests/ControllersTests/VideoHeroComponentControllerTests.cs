using BG.Feature.PageContent.Controllers;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class VideoHeroComponentControllerTests
    {
        private readonly Db _db;

        public VideoHeroComponentControllerTests()
        {
            _db = new Db();
        }

        [Fact]
        public void VideoHeroComponent_ResponseNotNull()
        {
            // Act
            var controller = new VideoHeroComponentController();

            const string name = "Test Item";
            var id = ID.NewID;

            var dbItem = new DbItem(name, id);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (RenderingContext.EnterContext(new Rendering() { Item = item }))
            {
                // Arrange
                var result = controller.GetHeroVideo();

                // Assert
                Assert.NotNull(result);
            }
        }
    }
}
