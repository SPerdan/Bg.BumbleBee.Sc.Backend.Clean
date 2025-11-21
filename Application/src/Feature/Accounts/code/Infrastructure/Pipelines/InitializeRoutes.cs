using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.Accounts.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute("SignIn", "api/signin".TrimStart('/'), new { controller = "AccountController", action = "SignIn" });
            RouteTable.Routes.MapRoute("SignUp", "api/signup".TrimStart('/'), new { controller = "AccountController", action = "SignUp" });
            RouteTable.Routes.MapRoute("DeleteAccount", "api/deleteaccount".TrimStart('/'), new { controller = "AccountController", action = "DeleteAccount" });
            RouteTable.Routes.MapRoute("ExternalCallback", "api/externalcallback".TrimStart('/'), new { controller = "AccountController", action = "ExternalCallback" });
            RouteTable.Routes.MapRoute("ChangePassword", "api/changepassword".TrimStart('/'), new { controller = "AccountController", action = "ChangePassword" });
        }
    }
}