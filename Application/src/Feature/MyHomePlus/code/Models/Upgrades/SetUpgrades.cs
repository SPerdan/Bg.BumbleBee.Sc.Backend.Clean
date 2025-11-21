using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Upgrades
{
	[ExcludeFromCodeCoverage]
	public class SetUpgrades
	{
		public int CategorySetId { get; set; }
		public List<SetUpgrade> UpgradeOptions { get; set; }
	}
}