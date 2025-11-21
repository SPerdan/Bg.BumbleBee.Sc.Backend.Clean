using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.ReturnsExtensions;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class PhasesServiceTests : IDisposable
    {
        private readonly Db _db;

        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IPhasesService _phasesService;

        public PhasesServiceTests()
        {
            _db = new Db();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _developmentsService = Substitute.For<IDevelopmentsService>();

            _phasesService = new PhasesService(_developmentsRepository, _developmentsService);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void PhasesList_Default_ReturnsItems()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            // Create items
            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            const string price = "34334343";
            const string title = "Unison House";

            var phaseItem = new Phase
            {
                Title = title,
                Available = "True",
                PriceRange = price.ToString(CultureInfo.InvariantCulture),
            };


            // Substitute
            _developmentsRepository.GetSiblingPhases(dataSourceItem).Returns(new List<Item> { dataSourceItem });
            _developmentsRepository.GetPhase(Arg.Any<Item>()).Returns(phaseItem);

            _developmentsService.GetRelatedDynamicsItem(Arg.Any<Item>()).Returns(dataSourceItem);

            _developmentsService
                .GetDevelopmentPriceRange(Arg.Any<string>(), Arg.Is<Item>(dataSourceItem), out Arg.Any<int>())
                .Returns(price);

            using (new ContextItemSwitcher(dataSourceItem))
            {
                // Act
                var result = _phasesService.PhasesList().ToList();

                // Assert
                Assert.NotNull(result);
                Assert.Equal(price, result.Select(x => x.PriceRange).FirstOrDefault());
                Assert.Equal(title, result.Select(x => x.Title).FirstOrDefault());
            }
        }

        [Fact]
        public void PhasesList_NotExistingPhase_ReturnsEmpty()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            // Create items
            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            // Substitute
            _developmentsRepository.GetSiblingPhases(dataSourceItem).Returns(new List<Item> { dataSourceItem });
            _developmentsRepository.GetPhase(Arg.Any<Item>()).ReturnsNull();

            using (new ContextItemSwitcher(dataSourceItem))
            {
                // Act
                var result = _phasesService.PhasesList().ToList();

                // Assert
                Assert.Empty(result);
            }
        }

        [Fact]
        public void PhasesList_SiblingPhasesReturnsException_ReturnsEmpty()
        {
            // Substitute
            _developmentsRepository.GetSiblingPhases(Arg.Any<Item>()).Throws(new Exception());

            // Act
            var result = _phasesService.PhasesList();

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void PhasesList_GetSiblingPhasesReturnsNull_ReturnsEmpty()
        {
            // Substitute
            _developmentsRepository.GetSiblingPhases(Arg.Any<Item>()).ReturnsNull();

            // Act
            var result = _phasesService.PhasesList();

            // Assert
            Assert.Empty(result);
        }
    }
}
