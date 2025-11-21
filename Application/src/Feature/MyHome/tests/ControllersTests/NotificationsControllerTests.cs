using BG.Feature.MyHome.Controllers;
using BG.Feature.MyHome.Models.Notifications;
using BG.Feature.MyHome.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.MyHome.Tests.ControllersTests
{
    public class NotificationsControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly INotificationsService _notificationsService;
        private readonly NotificationsController _notificationsController;

        public NotificationsControllerTests()
        {
            _db = new Db();
            _notificationsService = Substitute.For<INotificationsService>();
            _notificationsController = new NotificationsController(_notificationsService);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void GetNotifications_Default_ReturnsJsonSucces()
        {
            // arrange
            var model = new NotificationsModel()
            {
                Success = true,
                Items = new List<NotificationsItem>(),
            };

            _notificationsService.GetNotifications(Arg.Any<string>()).ReturnsForAnyArgs(model);

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _notificationsController.Notifications();

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetNotifications_Default_ReturnsJsonFailure()
        {
            // arrange
            var model = new NotificationsModel()
            {
                Success = false,
                Items = new List<NotificationsItem>(),
            };

            _notificationsService.GetNotifications(Arg.Any<string>()).ReturnsForAnyArgs(model);

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _notificationsController.Notifications();

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetNotifications_Default_Returns()
        {
            // arrange
            _notificationsService.GetNotifications(Arg.Any<string>()).Throws(new Exception());

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _notificationsController.Notifications();

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void ArchivedNotifications_Default_ReturnsJsonSuccess()
        {
            // arrange
            var model = new NotificationsModel()
            {
                Success = true,
                Items = new List<NotificationsItem>(),
            };

            _notificationsService.GetArchivedNotifications(Arg.Any<string>(), Arg.Any<string>()).ReturnsForAnyArgs(model);

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _notificationsController.ArchivedNotifications(Arg.Any<string>());

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void ArchivedNotifications_Default_ReturnsJsonFailure()
        {
            // arrange
            var model = new NotificationsModel()
            {
                Success = false,
                Items = new List<NotificationsItem>(),
            };

            _notificationsService.GetArchivedNotifications(Arg.Any<string>(), Arg.Any<string>()).ReturnsForAnyArgs(model);

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _notificationsController.ArchivedNotifications(Arg.Any<string>());

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void PostArchiveNotifications_Default_ReturnsJsonSuccess()
        {
            // arrange
            var model = new NotificationsModel()
            {
                Success = true
            };

            _notificationsService.SetArchiveNotification(Arg.Any<string>()).ReturnsForAnyArgs(model);

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _notificationsController.ArchiveNotifications(Arg.Any<string>());

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void PostArchiveNotifications_Default_ReturnsJsonFailure()
        {
            // arrange
            var model = new NotificationsModel()
            {
                Success = false,
            };

            _notificationsService.SetArchiveNotification(Arg.Any<string>()).ReturnsForAnyArgs(model);

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _notificationsController.ArchiveNotifications(Arg.Any<string>());

                //assert
                Assert.NotNull(result);
            }
        }
    }
}
