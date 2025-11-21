using BG.Feature.Accounts.Services;
using BG.Feature.Accounts.Tests.Helpers;
using BG.Foundation.EntityFramework.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Extensions;
using Sitecore.Mvc.Presentation;
using System;
using Xunit;

namespace BG.Feature.Accounts.Tests.ServicesTests
{
    public class AccountServiceTests : IDisposable
    {
        private readonly ISavedSearchesService _substituteSavedSearchesService;
        private readonly ISavedFavoritesService _substituteSavedFavoritesService;

        private readonly Db _db;

        // Will run before each test
        public AccountServiceTests()
        {
            _db = new Db();

            _substituteSavedSearchesService = Substitute.For<ISavedSearchesService>();
            _substituteSavedFavoritesService = Substitute.For<ISavedFavoritesService>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetRenderingContextItem_Default_ReturnsItem()
        {
            const string name = "Test Item";
            var id = ID.NewID;

            var dbItem = new DbItem(name, id);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // setup substitutes
            var accountService = new AccountService(_substituteSavedSearchesService, _substituteSavedFavoritesService);

            using (RenderingContext.EnterContext(new Rendering() {Item = item }))
            {
                // Act
                var result = accountService.GetRenderingContextItem();

                // Assert
                Assert.NotNull(result);
                Assert.Equal(name, result.DisplayName);
                Assert.Equal(id, result.ID);
            }
        }

        [Fact]
        public void GetRenderingContextItem_Default_ReturnsNull()
        {

            var accountService = new AccountService(_substituteSavedSearchesService, _substituteSavedFavoritesService);

            // Act
            var result = accountService.GetRenderingContextItem();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void RemoveAllUserReferences_Default_ReturnsTrue()
        {
            //arrange
            var userProfile = AccountsHelper.MockUserProfile();

            var accountService = new AccountService(_substituteSavedSearchesService, _substituteSavedFavoritesService);

            _substituteSavedSearchesService.RemoveAllByUser(userProfile.ObjectId.ToGuid()).Returns(true);
            _substituteSavedFavoritesService.RemoveAllByUserId(userProfile.ObjectId.ToGuid());

            //act
            accountService.RemoveAllUserReferences(userProfile);

            //assert
            _substituteSavedSearchesService.Received().RemoveAllByUser(userProfile.ObjectId.ToGuid());
            _substituteSavedFavoritesService.Received().RemoveAllByUserId(userProfile.ObjectId.ToGuid());
        }

        [Fact]
        public void RemoveAllUserReferences_Default_ReturnsException()
        {
            //Arrange
            var userProfile = AccountsHelper.MockUserProfile();

            var accountService = new AccountService(_substituteSavedSearchesService, _substituteSavedFavoritesService);

            _substituteSavedSearchesService.RemoveAllByUser(userProfile.ObjectId.ToGuid()).Throws(new Exception());

            //Act
            accountService.RemoveAllUserReferences(userProfile);

            //Assert
            _substituteSavedSearchesService.Received().RemoveAllByUser(userProfile.ObjectId.ToGuid());
        }
    }
}
