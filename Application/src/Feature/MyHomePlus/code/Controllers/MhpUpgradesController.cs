using BG.Feature.MyHomePlus.Models.Upgrades;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using Sitecore;
using Sitecore.Diagnostics;
using System;
using System.Web.Http;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
	public class MhpUpgradesController : JsonController
	{
		private readonly IMhpUpgradesService _mhpUpgradesService;
		public MhpUpgradesController(IMhpUpgradesService mhpUpgradesService)
		{
			_mhpUpgradesService = mhpUpgradesService;
		}

		public ActionResult Upgrades(AdminPlusUpgradeParameters upgradeParameters)
		{
            var model = new UpgradesInfo();
            if (Context.PageMode.IsNormal)
            {
				 model = _mhpUpgradesService.GetUpgradesInfo(upgradeParameters);
			}

			return View("~/Views/Feature/MyHomePlus/Upgrades.cshtml", model);
		}


        [ApiAuthorize]
		[System.Web.Mvc.HttpGet]
		public JsonResult UpgradesList(AdminPlusUpgradeParameters upgradeParameters)
		{
			try
			{
				var result = _mhpUpgradesService.GetUpgrades(upgradeParameters);
				return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);
			}
			catch (Exception ex)
			{
                Log.Error($"{ex.Message}", ex, typeof(MhpUpgradesController));
                return JsonFailure();

			}
		}

        [ApiAuthorize]
		[System.Web.Mvc.HttpPost]
		public JsonResult UpgradesList([FromBody] SetUpgrades upgrades, AdminPlusUpgradeParameters upgradesParameters)
		{
			try
			{
				var result = _mhpUpgradesService.SetAdminPlusUpgrades(upgrades, upgradesParameters);
                return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);

			}
			catch (Exception ex)
			{
                Log.Error($"{ex.Message}", ex, typeof(MhpUpgradesController));
                return JsonFailure();

			}
		}
	}
}