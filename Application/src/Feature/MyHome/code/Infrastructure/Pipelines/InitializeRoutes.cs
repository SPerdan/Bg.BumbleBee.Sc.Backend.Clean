using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.MyHome.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                "LogOut",
                "api/logout".TrimStart('/'),
                new { controller = "DashboardMenuController", action = "LogOut" });

            RouteTable.Routes.MapRoute(
                name: "SearchHistoryRouteApi",
                url: "api/searchhistory".TrimStart('/'),
                defaults: new { controller = "SearchHistory" });

            RouteTable.Routes.MapRoute(
              name: "SavedSearchRouteApi",
              url: "api/deletesavedsearch".TrimStart('/'),
              defaults: new { controller = "SearchHistory", action = "DeleteSavedSearch" });

            RouteTable.Routes.MapRoute(
             name: "AlertSavedSearchRouteApi",
             url: "api/managealert".TrimStart('/'),
             defaults: new { controller = "SearchHistory", action = "ManageAlert" });

            RouteTable.Routes.MapRoute(
                name: "NotificationsRouteApi",
                url: "api/notifications",
                defaults: new { controller = "Notifications", action = "Notifications" },
                namespaces: new[] { "BG.Feature.MyHome.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "ArchivedNotificationsRouteApi",
                url: "api/notifications/archived",
                defaults: new { controller = "Notifications", action = "ArchivedNotifications" },
                namespaces: new[] { "BG.Feature.MyHome.Controllers" });

            RouteTable.Routes.MapRoute(
               name: "ArchiveNotificationsRouteApi",
               url: "api/notifications/archive",
               defaults: new { controller = "Notifications", action = "ArchiveNotifications" },
               namespaces: new[] { "BG.Feature.MyHome.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "ManageAlertSavedSearchRoute",
                url: "api/managealertviaget".TrimStart('/'),
                defaults: new { controller = "SearchHistory", action = "ManageAlertViaGet" });

            RouteTable.Routes.MapRoute(
                name: "DeleteSearchSavedSearchRoute",
                url: "api/deletesavedsearchviaget".TrimStart('/'),
                defaults: new { controller = "SearchHistory", action = "DeleteSearch" });

        }
    }
}