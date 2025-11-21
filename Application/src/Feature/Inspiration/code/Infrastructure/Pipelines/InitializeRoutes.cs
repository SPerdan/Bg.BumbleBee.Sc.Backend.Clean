using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.Inspiration.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                name: "InspirationRouteApi",
                url: "search_api/inspiration/inspiration",
                defaults: new { controller = "Inspiration", action = "Inspiration" });

            RouteTable.Routes.MapRoute(
                name: "InspirationAllFiltersApi",
                url: "search_api/inspiration/inspirationallfilters",
                defaults: new { controller = "Inspiration", action = "GetAllInspirationFilters" });

        }
    }
}