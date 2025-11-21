using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class AdminPlusNotificationsServiceTests
    {
        private readonly IMhpApiHandlerService _mhpApiHandlerService;
        private readonly ISessionManagerService _sessionManagerService;

        private readonly AdminPlusNotificationsService _adminPlusNotificationsService;
        private const string Path = "/apiPath";

        public AdminPlusNotificationsServiceTests()
        {
            _mhpApiHandlerService = Substitute.For<IMhpApiHandlerService>();
            _sessionManagerService = Substitute.For<ISessionManagerService>();

            _adminPlusNotificationsService = new AdminPlusNotificationsService(_mhpApiHandlerService, _sessionManagerService);
        }


        [Fact]
        public void GetAdminPlusProperty_Default_ReturnsResults()
        {
            var modelUserProfile = new ContactInformation()
            {
                Email = "a@a.com"
            };

            var model = AdminPlusNotificationsItemList();

            //arrange
            _sessionManagerService.GetSessionValue<ContactInformation>(Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey)
                .ReturnsForAnyArgs(modelUserProfile);
            _mhpApiHandlerService.Get<List<AdminPlusNotificationsItem>>(Arg.Any<string>(), Arg.Any<Dictionary<string,string>>())
                .ReturnsForAnyArgs(model);

            // act
            var result = _adminPlusNotificationsService.GetNotifications(string.Empty, string.Empty);

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetAdminPlusProperty_Default_ReturnsException()
        {
            //arrange
            _mhpApiHandlerService.Get<List<AdminPlusNotificationsItem>>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ThrowsForAnyArgs(new Exception());

            // act
            var result = _adminPlusNotificationsService.GetNotifications(string.Empty, string.Empty);

            // assert
            Assert.Null(result.Success);
        }

        [Fact]
        public void SetAdminPlusProperty_Default_ReturnsResults()
        {
            //arrange
            var status = new AdminPlusStatus()
            {
                Message = "Notifications",
                Success = true
            };

            _mhpApiHandlerService.PostToAdminPlus<string>(Path, null)
                .ReturnsForAnyArgs(status);

            // act
            var result = _adminPlusNotificationsService.SetArchiveNotification(string.Empty);

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void SetAdminPlusProperty_Default_ReturnsException()
        {
            //arrange
            _mhpApiHandlerService.PostToAdminPlus<string>(Path, null)
                .ThrowsForAnyArgs(new Exception());

            // act
            var result = _adminPlusNotificationsService.SetArchiveNotification(string.Empty);

            // assert
            Assert.Null(result.Success);
        }

        private List<AdminPlusNotificationsItem> AdminPlusNotificationsItemList()
        {
            return new List<AdminPlusNotificationsItem>()
            {
                new AdminPlusNotificationsItem
                {
                    SiteCode = "D001",
                    Notifications =  new List<AdminPlusNotification>
                    {
                        new AdminPlusNotification()
                            {
                                Id = 1,
                                Message = "",
                                ActionUrl = "",
                                Action = true
                            }
                        }
                 },
                new AdminPlusNotificationsItem
                {
                    SiteCode = "D002",
                    Notifications =  new List<AdminPlusNotification>
                    {
                        new AdminPlusNotification()
                        {
                            Id = 2,
                            Message = "",
                            ActionUrl = "",
                            Action = true
                        }
                    }
                }
            };
        }
    }
}
