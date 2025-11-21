using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Upgrades
{
	[ExcludeFromCodeCoverage]
	public class Upgrade
	{
        public Upgrade()
        {
            UpgradeOptions = new List<UpgradeOption>();
        }
		public bool Selected { get; set; }
		public List<UpgradeOption> UpgradeOptions { get; set; }
        public string Status { get; set; }
        public string Tooltip { get; set; }
		public string Image { get; set; }
		public string Title { get; set; }
		public string Text { get; set; }
		public int Id { get; set; }
		public int IsMultiple { get; set; }
	}
}