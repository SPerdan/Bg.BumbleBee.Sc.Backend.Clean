using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Fields;
using System.Globalization;
using System.Linq;

namespace BG.Feature.PageContent.Services
{
    public class EventsCalendarService : IEventsCalendarService
    {
        public EventsCalendarModel GetCalendarEvents()
        {
            var data = new EventsCalendarModel();

            var eventsFolder = ItemExtensions.GetItemByPath(Constants.PageContent.EventsPath);
            if (eventsFolder == null)
            {
                return data;
            }

            var eventItems = eventsFolder.GetChildren().Where(x => x.TemplateID == Templates.EventCalendar.ID).ToList();
            if (!eventItems.Any())
            {
                return data;
            }

            var events = eventItems.Select(eventItem => new EventCalendarModel
            {
                Title = eventItem.Fields[Foundation.BaseTemplates.Templates.Base.Title].Value,
                Url = eventItem.LinkFieldUrl(Foundation.BaseTemplates.Templates.Base.Link) ?? string.Empty,
                Start = ParseDateField(eventItem.Fields[Templates.EventCalendar.Fields.StartDate], eventItem.Fields[Templates.EventCalendar.Fields.ExcludeTime]),
                End = ParseDateField(eventItem.Fields[Templates.EventCalendar.Fields.EndDate], eventItem.Fields[Templates.EventCalendar.Fields.ExcludeTime])
            }).ToList();

            data.CalendarEvents = events;

            return data;
        }

        private static string ParseDateField(DateField date, CheckboxField excludeTime)
        {
            var dateTime = Sitecore.DateUtil.IsoDateToDateTime(date.Value);
            return excludeTime.Checked ? dateTime.ToString(Constants.PageContent.DateFormat, CultureInfo.InvariantCulture) : dateTime.ToString(Constants.PageContent.EventDateTimeFormat, CultureInfo.InvariantCulture);
        }
    }
}
