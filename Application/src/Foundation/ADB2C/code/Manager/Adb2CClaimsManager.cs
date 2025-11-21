using BG.Foundation.ADB2C.Models;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace BG.Foundation.ADB2C.Manager
{
    public class Adb2CClaimsManager : IAdb2CClaimsManager
    {
        public string GetUserIdFromClaims(IEnumerable<Claim> userClaims)
        {
            try
            {
                return userClaims.FirstOrDefault(c => c.Type == Constants.Adb2CClaims.ObjectId)?.Value;
            }
            catch (Exception ex)
            {
                Log.Error($"Error when trying to retrieve user claims {ex.Message}", typeof(Adb2CClaimsManager));
            }
            return string.Empty;
        }

        public UserProfile GetUserProfileFromClaims(IEnumerable<Claim> userClaims)
        {
            try
            {
                return new UserProfile
                {
                    Email = userClaims?.FirstOrDefault(c => c.Type == Constants.Adb2CClaims.Email)?.Value,
                    ContactId = userClaims?.FirstOrDefault(c => c.Type == Constants.Adb2CClaims.ContactId)?.Value,
                    ObjectId = userClaims?.FirstOrDefault(c => c.Type == Constants.Adb2CClaims.ObjectId)?.Value,
                    IsNewUser = userClaims?.FirstOrDefault(c => c.Type == Constants.Adb2CClaims.IsNewUser)?.Value.ToBool()
                };
            }
            catch (Exception ex)
            {
                Log.Error($"Error when trying to retrieve user claims {ex.Message}", typeof(Adb2CClaimsManager));
                return new UserProfile();
            }
        }

        public string GetPreviousAction(IEnumerable<Claim> userClaims)
        {
            try
            {
                var policyName = userClaims.FirstOrDefault(c => c.Type == Constants.Adb2CClaims.PolicyName)?.Value;
                return policyName ?? string.Empty;
            }
            catch (Exception ex)
            {
                Log.Error($"Error when trying to retrieve user claims {ex.Message}", typeof(Adb2CClaimsManager));
                return string.Empty;
            }
        }
    }
}