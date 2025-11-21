using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Services;
using NSubstitute;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpPropertyControllerTests
    {
        private readonly MhpPropertyController _mhpPropertyController;

        public MhpPropertyControllerTests()
        {
            var mhpPropertyService = Substitute.For<IMhpPropertyService>();
            _mhpPropertyController = new MhpPropertyController(mhpPropertyService);
        }

        [Fact]
        public void GetPropertyBrowserTitle_ReturnsValue()
        {
            var actionResult = _mhpPropertyController.GetPropertyBrowserTitle();

            Assert.NotNull(actionResult);
        }
    }
}
