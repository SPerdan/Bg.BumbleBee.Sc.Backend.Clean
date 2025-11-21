using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades.PostModels;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
	public class AdminPlusUpgradesService : IAdminPlusUpgradesService
	{
		private readonly IMhpApiHandlerService _mhpApiHandlerService;
		private static readonly string UpgradesApiPath = Settings.GetSetting(Constants.AdminPlusSettings.MhpUpgradesApi);
		private static readonly string UpgradesPreviewApiPath = Settings.GetSetting(Constants.AdminPlusSettings.MhpUpgradesPreviewApi);

		public AdminPlusUpgradesService(IMhpApiHandlerService mhpApiHandlerService)
		{
			_mhpApiHandlerService = mhpApiHandlerService;
		}

		public AdminPlusUpgrades GetUpgrades(string userEmail, AdminPlusUpgradeParameters upgradesParameters)
		{
			var upgrades = new AdminPlusUpgrades();
			try
			{
				Dictionary<string, string> requestParams;
				string upgradesApi;
				if (!upgradesParameters.IsAdminPlusPreviewMode)
				{
					requestParams = new Dictionary<string, string>
					{
						{ Constants.AdminPlusRequestHeaders.UserEmail, userEmail},
						{ Constants.AdminPlusRequestHeaders.SiteCode, upgradesParameters.SiteCode},
						{ Constants.AdminPlusRequestHeaders.PlotCode, upgradesParameters.PlotCode},
						{ Constants.AdminPlusRequestHeaders.Language, upgradesParameters.Language }
					};

					upgradesApi = UpgradesApiPath;
				}
				else
				{
					requestParams = new Dictionary<string, string>
					{
						{ Constants.AdminPlusRequestHeaders.SetId, upgradesParameters.SetId.ToString()}
					};
					if (!string.IsNullOrEmpty(upgradesParameters.SiteCode) &&
						!string.IsNullOrEmpty(upgradesParameters.PlotCode))
					{
						requestParams.Add(Constants.AdminPlusRequestHeaders.SiteCode, upgradesParameters.SiteCode);
						requestParams.Add(Constants.AdminPlusRequestHeaders.PlotCode, upgradesParameters.PlotCode);
					}

					upgradesApi = UpgradesPreviewApiPath;
				}
				
				upgrades = _mhpApiHandlerService.Get<AdminPlusUpgrades>(upgradesApi, requestParams);
			}
			catch (Exception ex)
			{
				Log.Error($"MHP error property GetAdminPlusUpgrades {ex.Message}", this);
			}

			return upgrades;
		}

		public AdminPlusStatus SetUpgrades(AdminPlusSetUpgrades adminPlusSetUpgrades)
		{
			var status = new AdminPlusStatus();
			try
			{
				status = _mhpApiHandlerService.PostToAdminPlus<AdminPlusSetUpgrades>(UpgradesApiPath, adminPlusSetUpgrades);
			}
			catch (Exception ex)
			{
				Log.Error($"MHP error property PutUpgrades {ex.Message}", this);
			}

			return status;
		}

		public AdminPlusStatus SetUpgrades(AdminPlusSetPreviewUpgrades adminPlusSetPreviewUpgrades)
		{
			var status = new AdminPlusStatus();
			try
			{
				status = _mhpApiHandlerService.PostToAdminPlus<AdminPlusSetPreviewUpgrades>(UpgradesPreviewApiPath, adminPlusSetPreviewUpgrades);
			}
			catch (Exception ex)
			{
				Log.Error($"MHP error property Put Preview Upgrades {ex.Message}", this);
			}

			return status;
		}
	}
}