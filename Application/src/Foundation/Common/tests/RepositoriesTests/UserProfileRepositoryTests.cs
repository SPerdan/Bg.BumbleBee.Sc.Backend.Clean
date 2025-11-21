using BG.Foundation.ADB2C.Models;
using BG.Foundation.Common.Repositories;
using BG.Foundation.Common.Tests.Helpers;
using Sitecore.Collections;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Foundation.Common.Tests.RepositoriesTests
{
    public class UserProfileRepositoryTests : IDisposable
    {
        private readonly Db _db;

        public UserProfileRepositoryTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.EmailTemplate.WelcomeEmailTemplate] = "/sitecore/content/WelcomeEmailTemplates/WelcomeEmailTemplate";
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void GetEmailDataModel_Default_ReturnsModelData()
        {
            // Arrange
            var userProfile = new UserProfile
            {
                Email = "admin@admin.com"
            };

            const string subject = "Welcome from the Berkeley Group Portal";
            const string from = "test-sitecore-email@berkeleygroup.co.uk";
            const string bodyRichText = "bodyRichText test";
            const string bodyText = "bodyText test";

            var siteContext = SetFakeContext();

            var dbStructure = UserProfileHelper.SetDefaultStructure(subject, from, bodyRichText, bodyText);
            _db.Add(dbStructure);

            using (new SiteContextSwitcher(siteContext))
            {
                var repository = new UserProfileRepository();
                // Act
                var result = repository.GetWelcomeEmailModelData(userProfile);

                // Assert
                Assert.Equal(userProfile.Email, result.To);
                Assert.Equal(subject, result.Subject);
                Assert.Equal(from, result.From);
                Assert.Equal(bodyRichText, result.BodyRichText);
                Assert.Equal(bodyText, result.BodyText);
            }
        }
        
        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }
    }
}
