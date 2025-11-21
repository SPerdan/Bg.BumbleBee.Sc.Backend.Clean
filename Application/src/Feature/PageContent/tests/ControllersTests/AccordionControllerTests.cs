using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class AccordionControllerTests
    {
        [Fact]
        public void Accordion_Default_ResponseNotNull()
        {
            // setup substitutes
            var accordionService = Substitute.For<IAccordionService>();
            accordionService.GetAccordionContent().Returns(new AccordionModel());

            var accordionController = new AccordionController(accordionService);

            // Act
            var result = accordionController.AccordionTabs();

            // Assert
            Assert.NotNull(result);
        }
    }
}
