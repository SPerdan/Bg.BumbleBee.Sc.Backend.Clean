using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.Awards.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                name: "CustomRouteApi",
                url: "search_api/awards/awards",
                defaults: new { controller = "Awards", action = "Awards" });
        }
    }
}