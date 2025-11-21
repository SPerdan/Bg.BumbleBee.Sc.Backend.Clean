using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class ShowcaseControllerTests
    {

        [Fact]
        public void Showcase_Default_ResponseNotNull()
        {
            //Arrange
            var _db = new Db();
            var dbItem = new DbItem("NewsArticle", ID.NewID, ID.NewID);
            _db.Add(dbItem);

            var referencedItem = _db.GetItem(dbItem.ID); // news article item

            ShowcaseModel model = new ShowcaseModel();

            model.RenderingItem = referencedItem;

            model.Type = "news";

            model.Date = "16th April 2020";

            model.Link = "http://dev.berkeley.local/home/newsArticle";

            model.Title = "berkeley title";

            // setup substitutes
            var showcaseService = Substitute.For<IShowcaseService>();
            showcaseService.GetShowcaseCard().Returns(model);

            var showcaseController = new ShowcaseController(showcaseService);

            // Act
            var result = showcaseController.ShowCase();

            // Assert
            Assert.NotNull(result);
        }
    }
}
