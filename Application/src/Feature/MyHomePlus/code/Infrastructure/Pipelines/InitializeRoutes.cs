using Sitecore.Pipelines;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;
using System.Web.Routing;

namespace BG.Feature.MyHomePlus.Infrastructure.Pipelines
{
    [ExcludeFromCodeCoverage]
    public class InitializeRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapMvcAttributeRoutes();

            RouteTable.Routes.MapRoute(
                name: "MHPDevelopmentsRouteApi",
                url: "search_api/mhp/developments/list",
                defaults: new { controller = "MhpDevelopmentsSearch", action = "Developments" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPDevelopmentRouteApi",
                url: "search_api/mhp/developments/details",
                defaults: new { controller = "MhpDevelopmentsSearch", action = "Development" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPPropertiesRouteApi",
                url: "search_api/mhp/properties/list",
                defaults: new { controller = "MhpPropertiesSearch", action = "Properties" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPConstructionProgressRouteApi",
                url: "search_api/mhp/constructionprogress/list",
                defaults: new { controller = "MhpConstructionProgress", action = "Articles" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                "MHPPropertiesEndpointRouteApi",
                "api/mhp/properties",
                new { controller = "MhpApiPropertiesController", action = "GetProperties" },
                new[] { "BG.Feature.MyHomePlus.Controllers.ApiControllers" });

            RouteTable.Routes.MapRoute(
                "MHPPropertyEndpointRouteApi",
                "api/mhp/properties/property",
                new { controller = "MhpApiPropertiesController", action = "GetProperty" },
                new[] { "BG.Feature.MyHomePlus.Controllers.ApiControllers" });

            RouteTable.Routes.MapRoute(
                "MHPDevelopmentEndpointRouteApi",
                "api/mhp/development",
                new { controller = "MhpApiDevelopment", action = "Development" },
                new[] { "BG.Feature.MyHomePlus.Controllers.ApiControllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPFilingCabinetRouteApi",
                url: "api/mhp/properties/filingcabinet",
                defaults: new { controller = "MhpFilingCabinet", action = "FilingCabinetList" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPBuyingGuideSubSectionsRouteApi",
                url: "api/mhp/properties/buyingguide/section",
                defaults: new { controller = "MhpBuyingGuideController", action = "BuyingGuideSection" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPBuyingGuideSubSectionRouteApi",
                url: "api/mhp/properties/buyingguide/subsection",
                defaults: new { controller = "MhpBuyingGuideController", action = "BuyingGuideSubSection" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPLivingGuideSubSectionsRouteApi",
                url: "api/mhp/properties/livingguide/section",
                defaults: new { controller = "MhpLivingGuideController", action = "LivingGuideSection" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPLivingGuideSubSectionRouteApi",
                url: "api/mhp/properties/livingguide/subsection",
                defaults: new { controller = "MhpLivingGuideController", action = "LivingGuideSubSection" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPOptionsAndChoicesRouteApi",
                url: "api/mhp/optionsandchoices",
                defaults: new { controller = "MhpOptionsAndChoices", action = "OptionsAndChoicesList" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
                name: "MHPOptionRouteApi",
                url: "api/mhp/optionsandchoices/option",
                defaults: new { controller = "MhpOptionsAndChoices", action = "Option" },
                namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });

            RouteTable.Routes.MapRoute(
	            name: "MHPUpgradesRouteApi",
	            url: "api/mhp/upgrades",
	            defaults: new { controller = "MhpUpgrades", action = "UpgradesList" },
	            namespaces: new[] { "BG.Feature.MyHomePlus.Controllers" });
        }
    }
}