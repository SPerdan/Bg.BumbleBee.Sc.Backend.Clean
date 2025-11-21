using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Upgrades
{
	[ExcludeFromCodeCoverage]
    public class UpgradesInfo
    {
	    public string PlotCode { get; set; }
	    public string SiteCode { get; set; }
	    public string Language { get; set; }
		public string PendingStatusText { get; set; }
		public string ConfirmButtonText { get; set; }
		public string RequestButtonText { get; set; }
		public string ThankYouDescription { get; set; }
		public bool IsPurchaser { get; set; }
		public string SelectUpgradesDescription { get; set; }
		public string ConfirmSelectionDescription { get; set; }
	}
}