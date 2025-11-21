using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.GenericPageGrid.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                name: "GenericPageGridRouteApi",
                url: "search_api/genericpagegrid/getgrid",
                defaults: new { controller = "GenericPageGrid", action = "GetGrid" });
        }
    }
}