using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
	[ExcludeFromCodeCoverage]
	public class AdminPlusGuideParameters : AdminPlusBaseParameters
	{
		public int GuideId { get; set; }
		public int? SectionId { get; set; }
		public string SubSectionId { get; set; }
		
	}
}