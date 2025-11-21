using BG.Foundation.ADB2C.Models;
using BG.Foundation.MailNotifications.Models;

namespace BG.Foundation.Common.Repositories
{
    public interface IUserProfileRepository
    {
        EmailMessage GetWelcomeEmailModelData(UserProfile userProfile);
    }
}
