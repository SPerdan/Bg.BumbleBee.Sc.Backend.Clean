using BG.Feature.PageContent.Services;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Linq;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class EventsCalendarServiceTests : IDisposable
    {
        private readonly Db _db;

        public EventsCalendarServiceTests()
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
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void EventsCalendar_Default_ReturnsItems()
        {
            // Arrange & Create test items
            var siteContext = SetFakeContext();
            var dbItem1 = new DbItem("Event 1", ID.NewID, Templates.EventCalendar.ID)
            {
                new DbField("Title", Foundation.BaseTemplates.Templates.Base.Title)
                {
                    Value = "Event 1"
                },
                new DbField("Exclude time", Templates.EventCalendar.Fields.ExcludeTime)
                {
                    Value = "1"
                },
                new DbField("Start date", Templates.EventCalendar.Fields.StartDate)
                {
                    Value = "20140721T165159"
                }
            };
            var dbItem2 = new DbItem("Event 2", ID.NewID, Templates.EventCalendar.ID)
            {
                new DbField("Title", Foundation.BaseTemplates.Templates.Base.Title)
                {
                    Value = "Event 2"
                }
            };
            _db.Add(new DbItem("Home", ID.NewID)
            {
                new DbItem("Data", ID.NewID)
                {
                    new DbItem("PageContent", ID.NewID)
                    {
                        new DbItem("Events", ID.NewID) {dbItem1, dbItem2}
                    }
                }
            });

            var eventsCalendarService = new EventsCalendarService();

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                var result = eventsCalendarService.GetCalendarEvents();

                // Assert - Compare first items as in this case we have Lists
                Assert.Equal("Event 1", result.CalendarEvents.ToList()[0].Title);
                // Assert - Compare date format
                Assert.Equal("2014-07-21", result.CalendarEvents.ToList()[0].Start);
            }
        }

        [Fact]
        public void EventsCalendar_Default_ReturnsEmptyList()
        {
            // Arrange & Create test items
            var siteContext = SetFakeContext();
            _db.Add(new DbItem("Home", ID.NewID)
            {
                new DbItem("Data", ID.NewID)
                {
                    new DbItem("PageContent", ID.NewID)
                    {
                        new DbItem("Events", ID.NewID)
                    }
                }
            });

            var eventsCalendarService = new EventsCalendarService();

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                var result = eventsCalendarService.GetCalendarEvents();

                // Assert - Compare first items as in this case we have Lists
                Assert.Empty(result.CalendarEvents);
            }
        }

        [Fact]
        public void EventsCalendar_Default_MissingEventsFolder()
        {
            // Arrange & Create test items
            var siteContext = SetFakeContext();
            _db.Add(new DbItem("Home", ID.NewID)
            {
                new DbItem("Data", ID.NewID)
                {
                    new DbItem("PageContent", ID.NewID)
                }
            });

            var eventsCalendarService = new EventsCalendarService();

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                var result = eventsCalendarService.GetCalendarEvents();

                // Assert - Compare first items as in this case we have Lists
                Assert.Empty(result.CalendarEvents);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content"
            });
        }
    }
}
