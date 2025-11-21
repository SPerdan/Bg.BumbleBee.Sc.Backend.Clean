using BG.Foundation.ADB2C.Manager;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using Xunit;

namespace BG.Foundation.ADB2C.Tests.ManagerTests
{
    public class Adb2CClaimsManagerTests
    {
        private Adb2CClaimsManager Adb2CClaimsManager { get; }

        public Adb2CClaimsManagerTests()
        {
            Adb2CClaimsManager = new Adb2CClaimsManager();
        }

        [Fact]
        public void GetUserIdFromClaims_Default_ReturnsValue()
        {
            //Arrange
            var userId = Guid.NewGuid().ToString();
            var claims = new List<Claim>
            {
                new Claim(Constants.Adb2CClaims.ObjectId, userId)
            };

            //Act
            var result = Adb2CClaimsManager.GetUserIdFromClaims(claims);

            //Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetUserIdFromClaims_UserClaimNull_ReturnsEmpty()
        {
            //Act
            var result = Adb2CClaimsManager.GetUserIdFromClaims(null);

            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetUserIdFromClaims_NoObjectClaim_ReturnsNull()
        {
            //Arrange
            var userId = Guid.NewGuid().ToString();
            var claims = new List<Claim>
            {
                new Claim("fake_claim", userId)
            };

            //Act
            var result = Adb2CClaimsManager.GetUserIdFromClaims(claims);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetPreviousAction_Default_ReturnsValue()
        {
            //Arrange
            const string policyName = "B2C_1A_SignIn";

            var claims = new List<Claim>
            {
                new Claim(Constants.Adb2CClaims.PolicyName, policyName)
            };

            //Act
            var result = Adb2CClaimsManager.GetPreviousAction(claims);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(policyName, result);
        }

        [Fact]
        public void GetPreviousAction_UserClaimNull_ReturnsEmpty()
        {
            //Act
            var result = Adb2CClaimsManager.GetPreviousAction(null);

            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetUserProfileFromClaims_Default_ReturnsValue()
        {
            //Arrange
            const string email = "test@test.com";
            var objectId = Guid.NewGuid().ToString();
            var contactId = Guid.NewGuid().ToString();

            var claims = new List<Claim>
            {
                new Claim(Constants.Adb2CClaims.ObjectId, objectId),
                new Claim(Constants.Adb2CClaims.ContactId, contactId),
                new Claim(Constants.Adb2CClaims.Email, email)
            };

            //Act
            var result = Adb2CClaimsManager.GetUserProfileFromClaims(claims);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(email, result.Email);
            Assert.Equal(objectId, result.ObjectId);
            Assert.Equal(contactId, result.ContactId);
        }

        [Fact]
        public void GetUserProfileFromClaims_UserClaimNull_ReturnsEmpty()
        {
            //Act
            var result = Adb2CClaimsManager.GetUserProfileFromClaims(null);

            //Assert
            Assert.NotNull(result);
            Assert.Null(result.Email);
            Assert.Null(result.ObjectId);
            Assert.Null(result.ContactId);
        }

    }
}
