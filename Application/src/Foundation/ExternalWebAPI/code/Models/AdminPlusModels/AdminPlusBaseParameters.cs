using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
	[ExcludeFromCodeCoverage]
	public class AdminPlusBaseParameters
	{
		public string SiteCode { get; set; }
		public string PlotCode { get; set; }
		public string Language { get; set; }
		public string PageMode { get; set; }
		public bool IsAdminPlusPreviewMode => !string.IsNullOrEmpty(PageMode) && PageMode.ToLower() == Constants.PageMode.Preview;
		
	}
}