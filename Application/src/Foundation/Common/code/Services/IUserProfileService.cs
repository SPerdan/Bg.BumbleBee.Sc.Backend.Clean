using BG.Foundation.ADB2C.Models;
using BG.Foundation.ExternalWebAPI.Models;

namespace BG.Foundation.Common.Services
{
    public interface IUserProfileService
    {
        ContactInformation SetUserProfile(string policyName, UserProfile profile);
        void SendWelcomeEmailIfNeeded(UserProfile userProfile);
    }
}
