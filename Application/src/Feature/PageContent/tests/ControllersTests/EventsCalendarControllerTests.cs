using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using BG.Feature.PageContent.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class EventsCalendarControllerTests : IDisposable
    {
        private readonly Db _db;

        public EventsCalendarControllerTests()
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
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void EventsCalendar_Default_ResponseNotNull()
        {
            var eventsCalendarService = Substitute.For<IEventsCalendarService>();
            eventsCalendarService.GetCalendarEvents().Returns(new EventsCalendarModel());

            var eventsCalendarController = new EventsCalendarController(eventsCalendarService);

            var result = eventsCalendarController.EventsCalendar();

            Assert.NotNull(result);
        }

        [Fact]
        public void EventsCalendar_Default_ThrowsException()
        {
            var eventsCalendarService = Substitute.For<IEventsCalendarService>();
            eventsCalendarService.GetCalendarEvents().Throws(new Exception());

            var eventsCalendarController = new EventsCalendarController(eventsCalendarService);

            var siteContext = PageContentHelper.SetFakeContext();
            PageContentHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = eventsCalendarController.EventsCalendar();

                Assert.NotNull(result);
            }
        }
    }
}
