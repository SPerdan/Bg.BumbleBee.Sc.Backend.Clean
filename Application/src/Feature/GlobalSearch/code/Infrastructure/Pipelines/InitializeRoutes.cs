using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.GlobalSearch.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                name: "GlobalSearchRouteApi",
                url: "search_api/globalsearch/search",
                defaults: new { controller = "GlobalSearch", action = "Search" });
        }
    }
}