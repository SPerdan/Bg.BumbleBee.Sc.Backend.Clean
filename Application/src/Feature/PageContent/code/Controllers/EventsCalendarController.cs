using BG.Feature.PageContent.Services;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class EventsCalendarController : JsonController
    {
        private readonly IEventsCalendarService _eventCalendarService;

        public EventsCalendarController(IEventsCalendarService eventCalendarService)
        {
            _eventCalendarService = eventCalendarService;
        }

        // Get Events Calendar
        [ResolveCurrentSite]
        public JsonResult EventsCalendar()
        {
            try
            {
                var results = _eventCalendarService.GetCalendarEvents();

                return JsonSuccess(results);

            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(EventsCalendarController));
                return JsonFailure();
            }
        }
    }
}