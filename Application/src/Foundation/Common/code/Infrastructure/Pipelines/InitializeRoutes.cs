using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Foundation.Common.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();
            RouteTable.Routes.MapRoute("UpdateApplicationScope", "api/updateapplicationscope".TrimStart('/'), new { controller = "TrackingDetailsCookieController", action = "UpdateApplicationScope" });
            RouteTable.Routes.MapRoute("CheckUTMExceptions", "api/checkutmexceptions".TrimStart('/'), new { controller = "TrackingDetailsCookieController", action = "CheckUTMExceptions" });
        }
    }
}