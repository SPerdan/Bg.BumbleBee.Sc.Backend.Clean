using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    //todo after removing mocks from controller cover unit tests for it
    public class MhpBuyingProcessControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpBuyingProcessService _buyingProcessService;
        private readonly ISessionManagerService _sessionManagerService;
        
        public MhpBuyingProcessControllerTests()
        {
            _db = new Db();
            _buyingProcessService = Substitute.For<IMhpBuyingProcessService>();
            _sessionManagerService = Substitute.For<ISessionManagerService>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetBuyingProcess_Default_ReturnsResult()
        {
            var buyingProcessController = new MhpBuyingProcessController(_buyingProcessService, _sessionManagerService);

            var result = buyingProcessController.BuyingProcess();
            Assert.NotNull(result);
        }
    }
}
