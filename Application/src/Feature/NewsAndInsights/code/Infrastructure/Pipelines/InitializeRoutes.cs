using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.NewsAndInsights.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                name: "NewsRouteApi",
                url: "search_api/news/news",
                defaults: new { controller = "News", action = "News" });

            RouteTable.Routes.MapRoute(
                name: "NewsAllFiltersApi",
                url: "search_api/news/NewsAllFilters",
                defaults: new { controller = "News", action = "GetNewsAllFilters" });

        }
    }
}