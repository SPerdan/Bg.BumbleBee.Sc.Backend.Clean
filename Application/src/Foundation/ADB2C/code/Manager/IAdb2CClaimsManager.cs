using BG.Foundation.ADB2C.Models;
using System.Collections.Generic;
using System.Security.Claims;

namespace BG.Foundation.ADB2C.Manager
{
    public interface IAdb2CClaimsManager
    {
        string GetUserIdFromClaims(IEnumerable<Claim> userClaims);

        UserProfile GetUserProfileFromClaims(IEnumerable<Claim> userClaims);

        string GetPreviousAction(IEnumerable<Claim> userClaims);
    }
}
