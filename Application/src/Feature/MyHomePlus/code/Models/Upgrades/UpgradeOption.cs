using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Upgrades
{
	[ExcludeFromCodeCoverage]
	public class UpgradeOption 
	{
		public bool Selected { get; set; }
		public string PriceDetails { get; set; }
		public string Status { get; set; }
		public string Image { get; set; }
		public string Title { get; set; }
		public string Text { get; set; }
		public int Id { get; set; }
	}
}