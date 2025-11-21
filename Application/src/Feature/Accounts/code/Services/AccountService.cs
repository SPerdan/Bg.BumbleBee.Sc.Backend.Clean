using BG.Foundation.ADB2C.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.EntityFramework.Services;
using Sitecore.Configuration;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Extensions;
using Sitecore.Security.Accounts;
using System;
using System.Web;

namespace BG.Feature.Accounts.Services
{
	public class AccountService : IAccountService
	{
		private readonly ISavedSearchesService _savedSearchesService;
		private readonly ISavedFavoritesService _savedFavoritesService;

		public AccountService(ISavedSearchesService savedSearchesService, ISavedFavoritesService savedFavoritesService)
		{
			_savedSearchesService = savedSearchesService;
			_savedFavoritesService = savedFavoritesService;
		}

		public Item GetRenderingContextItem()
		{
			return ItemExtensions.GetRenderingDataSourceItem();
		}

		public void RemoveAllUserReferences(UserProfile userProfile)
		{
			try
			{
				if (userProfile != null)
				{
					_savedSearchesService.RemoveAllByUser(userProfile.ObjectId.ToGuid());
					_savedFavoritesService.RemoveAllByUserId(userProfile.ObjectId.ToGuid());
				}
			}
			catch (Exception ex)
			{
				Log.Error($"Error on AccountService, RemoveAllUserReferences: Message: {ex.Message} StackTrace: {ex.StackTrace}", ex, this);
			}
		}
		public bool IsMhpUser()
		{
			return Sitecore.Context.User.IsInRole(
				Role.FromName(Settings.GetSetting(BG.Foundation.Utilities.Constants.SettingsItems.MhpUserRole)));
		}
		public bool IsMhUser()
		{
			return Sitecore.Context.User.IsInRole(
				Role.FromName(Settings.GetSetting(BG.Foundation.Utilities.Constants.SettingsItems.MhUserRole)));
		}
		public void RedirectLoggedInUser()
		{
			if (IsMhpUser())
			{
				HttpContext.Current.Response.Redirect(ItemExtensions.GetPageUrlFromReferencedItem(
					BG.Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MhpRedirectAfterSignIn,
					BG.Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem));
			}
			else if (IsMhUser())
			{
				HttpContext.Current.Response.Redirect(ItemExtensions.GetPageUrlFromReferencedItem(
					BG.Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignIn,
					BG.Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem));
			}
		}
	}
}