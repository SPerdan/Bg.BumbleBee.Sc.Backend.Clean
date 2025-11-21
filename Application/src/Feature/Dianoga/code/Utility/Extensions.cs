using Dianoga.WebP;
using Sitecore.Resources.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Feature.Dianoga.Utility
{
	public static class Extensions
	{
		public static void AddCustomOptions(this MediaRequest request, HttpContext context)
		{
			var customExtension = GetCustomOptions(context);
			if (!string.IsNullOrEmpty(customExtension))
			{
				request.Options.CustomOptions["extension"] = customExtension;
			}
		}
		public static string GetCustomOptions(HttpContext context)
		{
			if ((context != null &&
				context.Request.QueryString != null &&
				context.Request.QueryString["extension"] != null &&
				context.Request.QueryString["extension"].Contains("webp")) ||
				!Helpers.CdnEnabled &&
				context.BrowserSupportsWebP())
				return "webp";
			return string.Empty;
		}
	}
}