using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using BG.Feature.PageContent.Tests.Helpers;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class SimpleContentCardsServiceTests
    {
        private readonly List<SimpleContentCardModel> _simpleContentCardModels;

        public SimpleContentCardsServiceTests()
        {
            _simpleContentCardModels = GetMockSimpleContentCards();
        }

        [Fact]
        public void GetSimpleContentCards_Default_ReturnsNotNull()
        {
            // Assert
            Assert.NotNull(_simpleContentCardModels);
        }

        [Fact]
        public void GetSimpleContentCards_Default_ReturnsValues()
        {
            // Assert
            Assert.True(_simpleContentCardModels.Any());
        }

        [Fact]
        public void GetSimpleContentCards_Default_ReturnsValidValues()
        {
            // Act
            var simpleContentCard = _simpleContentCardModels.FirstOrDefault();
            // Assert
            Assert.True(!string.IsNullOrEmpty(simpleContentCard.Text) && !string.IsNullOrEmpty(simpleContentCard.Title));
        }

        [Fact]
        public void GetSimpleContentCards_Default_ReturnsEmpty()
        {
            var dbItem = new DbItem("Test Item", ID.NewID);
            var db = new Db() { dbItem };
            var newId = ID.NewID;
            db.Add(new DbItem("Test", newId));
            var dataRootItem = db.GetItem(newId);

            using (RenderingContext.EnterContext(new Rendering() { Item = dataRootItem }))
            {
                var simpleContentCardsService = new SimpleContentCardsService();

                // Act
                var result = simpleContentCardsService.GetSimpleContentCards();

                // Assert
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetSimpleContentCard_Default_ReturnsItem()
        {
            // Assert
            Assert.True(_simpleContentCardModels.Count == 2);
        }

        [Fact]
        public void GetSimpleContentCard_Default_ReturnsNull()
        {
            var simpleContentCardsService = new SimpleContentCardsService();

            // Act
            var result = simpleContentCardsService.GetSimpleContentCard();

            // Assert
            Assert.Null(result);
        }

        #region Private Methods
        private List<SimpleContentCardModel> GetMockSimpleContentCards()
        {
            var dbItem = new DbItem("Test Item", ID.NewID);
            var db = new Db() { dbItem };
            var item = PageContentHelper.BuildDummySimpleContentCardsList(db);

            var dataRootItem = db.GetItem(item.ID);

            using (RenderingContext.EnterContext(new Rendering() { Item = dataRootItem }))
            {
                // Act
                var service = new SimpleContentCardsService();
                var simpleContentCards = service.GetSimpleContentCards();

                // Assert
                return (List<SimpleContentCardModel>)simpleContentCards;
            }
        }
        #endregion
    }
}
