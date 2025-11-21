using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.Developments.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                name: "LocalAreaRouteApi",
                url: "search_api/localareas",
                defaults: new { controller = "LocalAreas", action = "LocalAreas" });

            RouteTable.Routes.MapRoute(
                name: "PropertyLocalAreaRouteApi",
                url: "search_api/propertylocalareas",
                defaults: new { controller = "LocalAreas", action = "PropertyLocalAreas" });

            RouteTable.Routes.MapRoute(
                name: "AvailableUnitsRouteApi",
                url: "search_api/availableunits",
                defaults: new { controller = "AvailableUnits", action = "AvailableUnits" });

            RouteTable.Routes.MapRoute(
                name: "PropertiesRouteApi",
                url: "search_api/properties",
                defaults: new { controller = "Properties", action = "Properties" });

            RouteTable.Routes.MapRoute(
                name: "CollectionRouteApi",
                url: "search_api/collection",
                defaults: new { controller = "Collection", action = "CollectionOfProperties" });

            RouteTable.Routes.MapRoute(
                name: "DevelopmentsRouteApi",
                url: "search_api/developments/list",
                defaults: new { controller = "DevelopmentsSearch", action = "Developments" },
                namespaces: new[] { "BG.Feature.Developments.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "DevelopmentsByListApi",
                url: "search_api/developments/getbylist",
                defaults: new { controller = "DevelopmentsSearch", action = "ListOfDevelopments" },
                namespaces: new[] { "BG.Feature.Developments.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "DevelopmentsHelpToBuyRouteApi",
                url: "search_api/developmentshelptobuy/list",
                defaults: new { controller = "DevelopmentsSearch", action = "DevelopmentsHelpToBuy" },
                namespaces: new[] { "BG.Feature.Developments.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "DevelopmentRouteApi",
                url: "search_api/developments/details",
                defaults: new { controller = "DevelopmentsSearch", action = "Development" },
                namespaces: new[] { "BG.Feature.Developments.Controllers" });

            RouteTable.Routes.MapRoute(
                "savedfavoritescallback",
                "api/savedfavoritescallback".TrimStart('/'),
                new { controller = "QuickAccessMenuController", action = "SavedFavoritesCallback" });

            RouteTable.Routes.MapRoute(
                "quickaccessmenu",
                "api/quickaccessmenu".TrimStart('/'),
                new { controller = "QuickAccessMenuController", action = "SaveOrRemove" });

            RouteTable.Routes.MapRoute(
                name: "CommercialUnitsRouteApi",
                url: "search_api/commercialunits/list",
                defaults: new { controller = "DevelopmentsSearch", action = "CommercialUnits" },
                namespaces: new[] { "BG.Feature.Developments.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "CommercialUnitRouteApi",
                url: "search_api/commercialunits/details",
                defaults: new { controller = "DevelopmentsSearch", action = "CommercialUnit" },
                namespaces: new[] { "BG.Feature.Developments.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "DevelopmentsSearchPageRouteApi",
                url: "search_api/developmentsresults/list",
                defaults: new { controller = "DevelopmentsSearchPage", action = "Developments" });

            RouteTable.Routes.MapRoute(
                name: "DevelopmentsSearchPageRouteAlertApi",
                url: "search_api/search/savedsearch",
                defaults: new { controller = "DevelopmentsSearchPage", action = "SaveSearchAndAlert" });

            RouteTable.Routes.MapRoute(
               name: "SavedFavoritesDevelopmentsList",
               url: "search_api/savedfavoriteproperties",
               defaults: new { controller = "SavedFavoriteProperties" });

            RouteTable.Routes.MapRoute(
                name: "DevelopmentSuggestionsRouteApi",
                url: "search_api/developments/suggestions",
                defaults: new { controller = "DevelopmentsSearch", action = "Suggestions" },
                namespaces: new[] { "BG.Feature.Developments.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "SendNotificationEmail", 
                url: "api/sendnotificationemail".TrimStart('/'), 
                defaults: new { controller = "NotificationEmailController", action = "SendNotificationEmail" });

        }
    }
}