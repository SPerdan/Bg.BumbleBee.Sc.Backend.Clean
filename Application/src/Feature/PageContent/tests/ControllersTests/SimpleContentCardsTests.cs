using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class SimpleContentCardsTests
    {
        [Fact]
        public void SimpleContentCards_Default_ResponseNotNull()
        {

            // setup substitutes
            var substituteSimpleContentCardsService = Substitute.For<ISimpleContentCardsService>();
            substituteSimpleContentCardsService.GetSimpleContentCards().Returns(new List<SimpleContentCardModel>());

            var simpleContentCardsController = new SimpleContentCardsController(substituteSimpleContentCardsService);

            // Act
            var result = simpleContentCardsController.SimpleContentCards();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void SimpleContentCard_Default_ResponseNotNull()
        {
            // Create test item
            var dbItem = new DbItem("Item", ID.NewID);
            var db = new Db() { dbItem };
            var simpleContentCardModel = new SimpleContentCardModel();
            simpleContentCardModel.Item = db.GetItem(dbItem.ID);

            // setup substitutes
            var substituteSimpleContentCardsService = Substitute.For<ISimpleContentCardsService>();
            substituteSimpleContentCardsService.GetSimpleContentCard().Returns(simpleContentCardModel);

            var simpleContentCardsController = new SimpleContentCardsController(substituteSimpleContentCardsService);

            // Act
            var result = simpleContentCardsController.SimpleContentCard();

            // Assert
            Assert.NotNull(result);
        }

    }
}
