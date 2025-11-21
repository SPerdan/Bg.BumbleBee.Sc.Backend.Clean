using BG.Foundation.BumbleBeeScSettings.Models;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Developments
{
	[ExcludeFromCodeCoverage]
	public class DevelopmentItem
	{
		public string Name { get; set; }

		public string Address { get; set; }

		public string ShortDescription { get; set; }
		
		public Button ViewDevelopmentButton { get; set; }

		public Image PreviewImage { get; set; }

		public DevelopmentBrand Brand { get; set; }

		public Button MeetTheTeamButton { get; set; }

		public Button ConstructionProgressButton { get; set; }

		public Button AboutMyDevelopmentButton { get; set; }
	}
}