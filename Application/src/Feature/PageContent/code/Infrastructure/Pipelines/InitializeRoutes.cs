using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.PageContent.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                name: "EventsCalendarRouteApi",
                url: "search_api/eventscalendar",
                defaults: new { controller = "EventsCalendar", action = "EventsCalendar" });

            RouteTable.Routes.MapRoute(
                name: "GenericNews",
                url: "search_api/genericnews",
                defaults: new { controller = "GenericNews", action = "GetGenericNews" });
        }
    }
}