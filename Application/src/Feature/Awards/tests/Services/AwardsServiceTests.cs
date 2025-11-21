using BG.Feature.Awards.Repositories;
using BG.Feature.Awards.Services;
using BG.Feature.Awards.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Awards.Tests.Services
{
    public class AwardsServiceTests : IDisposable
    {
        Db _db { get; set; }

        public AwardsServiceTests()
        {
            _db = new Db();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void GetAwardsYears_Default_ReturnsItem()
        {
            var dbAwardItems = AwardsHelper.SetAwardsFolder();
            _db.Add(dbAwardItems);

            var awardItems = _db.GetItem(dbAwardItems.ID);

            var awardYears = AwardsHelper.GetAwardsList(awardItems);

            var substituteAwardsRepository = Substitute.For<IAwardsRepository>();
            substituteAwardsRepository.GetAwardsYears().Returns(awardYears);

            var awardsService = new AwardsService(substituteAwardsRepository);

            var result = awardsService.GetAwardsYears();

            Assert.Equal(awardYears, result);
        }

        [Fact]
        public void GetAwardsYears_Default_ThrowsException()
        {
            var substituteAwardsRepository = Substitute.For<IAwardsRepository>();
            substituteAwardsRepository.GetAwardsYears().Throws(new Exception());

            var awardsService = new AwardsService(substituteAwardsRepository);

            var result = awardsService.GetAwardsYears();

            Assert.Empty(result);
        }
    }
}
