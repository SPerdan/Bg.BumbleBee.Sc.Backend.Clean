using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation.Models
{
    [ExcludeFromCodeCoverage]
    public class TopNavigationProfileIconModel
    {
        public string IconName { get; set; }

        public string Title { get; set; }

        public string IconId { get; set; }

        public string DefaultUrl { get; set; }

        public string SecondaryUrl { get; set; }

        public string ProfileLabel { get; set; }

        public string UserFirstName { get; set; }

        public bool UserProfileExist { get; set; }
    }
}