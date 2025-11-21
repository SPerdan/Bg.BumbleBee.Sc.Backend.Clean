using BG.Foundation.ADB2C.Models;
using Sitecore.Data.Items;

namespace BG.Feature.Accounts.Services
{
    public interface IAccountService
    {
        Item GetRenderingContextItem();
        void RemoveAllUserReferences(UserProfile userProfile);
        bool IsMhpUser();
        bool IsMhUser();
        void RedirectLoggedInUser();
        

    }
}
