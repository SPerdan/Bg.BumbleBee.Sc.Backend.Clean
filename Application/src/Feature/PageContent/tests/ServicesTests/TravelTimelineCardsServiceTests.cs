using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Repositories;
using BG.Feature.PageContent.Services;
using BG.Feature.PageContent.Tests.Helpers;
using NSubstitute;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class TravelTimelineCardsServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IPageContentRepository _substitutePageContentRepository;

        // Will run before each test
        public TravelTimelineCardsServiceTests()
        {
            _db = new Db();
            _substitutePageContentRepository = Substitute.For<IPageContentRepository>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void PopulateTimelineCards_Default_ReturnsListItems()
        {
            // Arrange
            var DummyDataTravelTimelineCardsFolderItem = PageContentHelper.BuildDummyTravelTimelineCardStruct(_db);
            var dataRootItem = _db.GetItem(DummyDataTravelTimelineCardsFolderItem.ID);

            var Expected = new TravelTimelineContainer
            {
                TravelTimelineThemeColour = "#000000",
                TravelTimelineCards = PageContentHelper.PopulateTravelTimelineCards()
            };

            var DummyCardItems = new List<Item>();
            foreach (var item in DummyDataTravelTimelineCardsFolderItem.Children)
            {
                DummyCardItems.Add(_db.GetItem(item.ID));
            }
            _substitutePageContentRepository
                .GetTravelTimelineCards(Arg.Any<IEnumerable<Item>>())
                .Returns(PageContentHelper.PopulateTravelTimelineCards());

            _substitutePageContentRepository
                .GetTravelTimelineCardSubItems(Arg.Any<IEnumerable<Item>>())
                .Returns(PageContentHelper.PopulateTravelTimelineSubCardElements(3));

            using (RenderingContext.EnterContext(new Rendering() { Item = dataRootItem }))
            {
                // Act
                var TravelTimelineCardsService = new TravelTimelineCardsService(_substitutePageContentRepository);
                var Result = TravelTimelineCardsService.PopulateTravelTimelineCards();

                // Assert
                Assert.Equal(Expected.TravelTimelineCards.Count(), Result.TravelTimelineCards.Count());
            }
        }

        [Fact]
        public void PopulateTimelineCards_EmptyThemeColour()
        {
            // Arrange
            var DummyDataTravelTimelineCardsFolderItem = PageContentHelper.BuildDummyTravelTimelineCardStruct(_db, false);
            var dataRootItem = _db.GetItem(DummyDataTravelTimelineCardsFolderItem.ID);

            var Expected = new TravelTimelineContainer
            {
                TravelTimelineThemeColour = "",
                TravelTimelineCards = PageContentHelper.PopulateTravelTimelineCards()
            };

            var DummyCardItems = new List<Item>();
            foreach (var item in DummyDataTravelTimelineCardsFolderItem.Children)
            {
                DummyCardItems.Add(_db.GetItem(item.ID));
            }
            _substitutePageContentRepository
                .GetTravelTimelineCards(Arg.Any<IEnumerable<Item>>())
                .Returns(PageContentHelper.PopulateTravelTimelineCards());

            _substitutePageContentRepository
                .GetTravelTimelineCardSubItems(Arg.Any<IEnumerable<Item>>())
                .Returns(PageContentHelper.PopulateTravelTimelineSubCardElements(3));

            using (RenderingContext.EnterContext(new Rendering() { Item = dataRootItem }))
            {
                // Act
                var TravelTimelineCardsService = new TravelTimelineCardsService(_substitutePageContentRepository);
                var Result = TravelTimelineCardsService.PopulateTravelTimelineCards();

                // Assert
                Assert.Equal(Expected.TravelTimelineThemeColour, Result.TravelTimelineThemeColour);
                Assert.Equal(Expected.TravelTimelineCards.Count(), Result.TravelTimelineCards.Count());
            }
        }

        [Fact]
        public void PopulateTimelineCards_Error_EmptyCardsModel()
        {
            // Arrange
            var DummyDataTravelTimelineCardsFolderItem = PageContentHelper.BuildDummyTravelTimelineCardStruct(_db, false);
            var dataRootItem = _db.GetItem(DummyDataTravelTimelineCardsFolderItem.ID);

            var Expected = new TravelTimelineContainer
            {
                TravelTimelineThemeColour = "",
                TravelTimelineCards = new List<TravelTimelineCard>()
            };

            var DummyCardItems = new List<Item>();
            foreach (var item in DummyDataTravelTimelineCardsFolderItem.Children)
            {
                DummyCardItems.Add(_db.GetItem(item.ID));
            }
            _substitutePageContentRepository
                .GetTravelTimelineCards(Arg.Any<IEnumerable<Item>>())
                .Returns(new List<TravelTimelineCard>());

            using (RenderingContext.EnterContext(new Rendering() { Item = dataRootItem }))
            {
                // Act
                var TravelTimelineCardsService = new TravelTimelineCardsService(_substitutePageContentRepository);
                var Result = TravelTimelineCardsService.PopulateTravelTimelineCards();

                // Assert
                Assert.Equal(Expected.TravelTimelineCards.Count(), Result.TravelTimelineCards.Count());
            }
        }

        [Fact]
        public void PopulateTimelineCards_Error_ExceptionThrown()
        {
            // Arrange
            var DummyDataTravelTimelineCardsFolderItem = PageContentHelper.BuildDummyTravelTimelineCardStruct(_db);
            var dataRootItem = _db.GetItem(DummyDataTravelTimelineCardsFolderItem.ID);

            _substitutePageContentRepository
                .WhenForAnyArgs(x => x.GetTravelTimelineCards(default))
                .Do(call => throw new Exception("Dummy Exception Thrown"));

            // Act
            using (RenderingContext.EnterContext(new Rendering() { Item = dataRootItem }))
            {
                // Act
                var TravelTimelineCardsService = new TravelTimelineCardsService(_substitutePageContentRepository);
                var Result = TravelTimelineCardsService.PopulateTravelTimelineCards();

                // Assert
                Assert.Null(Result);
            }
        }

    }
}
