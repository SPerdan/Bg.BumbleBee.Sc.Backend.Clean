using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Sitecore.Data.Items;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class TimelineCardsControllerTests
    {
        [Fact]
        public void TimelineCards_Default_ResponseNotNull()
        {
            var substituteTimelineCardsService = Substitute.For<ITimelineCardsService>();
            substituteTimelineCardsService.PopulateTimelineCards().Returns(new List<Item>());

            var timelineCardsController = new TimelineCardsController(substituteTimelineCardsService);

            var result = timelineCardsController.TimelineCards();

            Assert.NotNull(result);
        }
    }
}
