using BG.Feature.MyHome.Services;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.MyHome.Tests.ServicesTests
{
    public class NotificationsServiceTests : IDisposable
    {
        private readonly IAdminPlusNotificationsService _adminPlusNotificationsService;
        private readonly IMhpDevelopmentService _mhpDevelopmentService;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        private readonly NotificationsService _notificationsService;
        private readonly Db _db;

        public NotificationsServiceTests()
        {
            _db = new Db();

            _adminPlusNotificationsService = Substitute.For<IAdminPlusNotificationsService>();
            _mhpDevelopmentService = Substitute.For<IMhpDevelopmentService>();
            _dictionaryExtensions = Substitute.For<IDictionaryExtensions>();

            _notificationsService = new NotificationsService(_adminPlusNotificationsService, _mhpDevelopmentService, _dictionaryExtensions);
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
        public void GetNotifications_Default_ReturnsData()
        {
           
            var developmentTitleId = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");

            //create developmentItem1
            var developmentId1 = ID.NewID;

           var developmentItem1 = CreateItem(_db,"development1","London1", developmentId1, developmentTitleId);

            //create developmentItem2
            var developmentId2 = ID.NewID;

            var developmentItem2 = CreateItem(_db, "development2", "London2", developmentId2, developmentTitleId);

            //create propertyItem1
            var propertyId1 = ID.NewID;

            var dbPropertyItem1 = new DbItem("property1", propertyId1);
            _db.Add(dbPropertyItem1);
            var propertyItem1 = _db.GetItem(dbPropertyItem1.ID);

            //create propertyItem2
            var propertyId2 = ID.NewID;

            var dbPropertyItem2 = new DbItem("property2", propertyId2);
            _db.Add(dbPropertyItem2);
            var propertyItem2 = _db.GetItem(dbPropertyItem2.ID);

            var adminPlusNotificationsModel = CreateAdminPlusNotificationsModel();
            _adminPlusNotificationsService.GetNotifications(Arg.Any<string>(), Sitecore.Context.Language.ToString())
                .ReturnsForAnyArgs(adminPlusNotificationsModel);

            _mhpDevelopmentService.GetProperty("D001").Returns(propertyItem1);
            _mhpDevelopmentService.GetDevelopment(propertyItem1).Returns(developmentItem1);

            _mhpDevelopmentService.GetProperty("D002").Returns(propertyItem2);
            _mhpDevelopmentService.GetDevelopment(propertyItem2).Returns(developmentItem2);

            var result = _notificationsService.GetNotifications(string.Empty);

            Assert.NotNull(result);
            Assert.Equal(adminPlusNotificationsModel.AdminPlusItems.Count, result.Items.Count);
            Assert.Equal(developmentId1.ToShortID().ToString(), result.Items.FirstOrDefault().DevelopmentId);
            Assert.Equal(developmentId2.ToShortID().ToString(), result.Items.LastOrDefault().DevelopmentId);
        }

        [Fact]
        public void GetNotifications_Default_ReturnsEmpty()
        {
            _adminPlusNotificationsService.GetNotifications(Arg.Any<string>(), Sitecore.Context.Language.ToString())
                .ReturnsForAnyArgs(new AdminPlusNotificationsModel());

            var result = _notificationsService.GetNotifications(string.Empty);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetNotifications_Default_AdminPlusItemsNull()
        {
            var model = new AdminPlusNotificationsModel()
            {
                AdminPlusItems = null
            };

            _adminPlusNotificationsService.GetNotifications(Arg.Any<string>(), Sitecore.Context.Language.ToString())
                .ReturnsForAnyArgs(model);

            var result = _notificationsService.GetNotifications(string.Empty);

            Assert.False(result.Success);
        }

        [Fact]
        public void GetArchivedNotifications_Default_ReturnsData()
        {
            var developmentTitleId = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");

            //create developmentItem1
            var developmentId1 = ID.NewID;

            var developmentItem1 = CreateItem(_db, "development1", "London1", developmentId1, developmentTitleId);

            //create developmentItem2
            var developmentId2 = ID.NewID;

            var developmentItem2 = CreateItem(_db, "development2", "London2", developmentId2, developmentTitleId);

            //create propertyItem1
            var propertyId1 = ID.NewID;

            var dbPropertyItem1 = new DbItem("property1", propertyId1);
            _db.Add(dbPropertyItem1);
            var propertyItem1 = _db.GetItem(dbPropertyItem1.ID);

            //create propertyItem2
            var propertyId2 = ID.NewID;

            var dbPropertyItem2 = new DbItem("property2", propertyId2);
            _db.Add(dbPropertyItem2);
            var propertyItem2 = _db.GetItem(dbPropertyItem2.ID);

            var adminPlusNotificationsModel = CreateAdminPlusNotificationsModel();
            _adminPlusNotificationsService.GetNotifications(Arg.Any<string>(), Sitecore.Context.Language.ToString())
                .ReturnsForAnyArgs(adminPlusNotificationsModel);

            _mhpDevelopmentService.GetProperty("D001").Returns(propertyItem1);
            _mhpDevelopmentService.GetDevelopment(propertyItem1).Returns(developmentItem1);

            _mhpDevelopmentService.GetProperty("D002").Returns(propertyItem2);
            _mhpDevelopmentService.GetDevelopment(propertyItem2).Returns(developmentItem2);

            var result = _notificationsService.GetArchivedNotifications(string.Empty, developmentId1.ToShortID().ToString());

            Assert.NotNull(result);
            Assert.Single(result.Items);
        }

        [Fact]
        public void SetNotifications_Default_ReturnsTrue()
        {
            var model = new AdminPlusStatus()
            {
                Success = true
            };

            _adminPlusNotificationsService.SetArchiveNotification(Arg.Any<string>()).ReturnsForAnyArgs(model);

            var result = _notificationsService.SetArchiveNotification(string.Empty);

            Assert.True(result.Success);
        }

        [Fact]
        public void SetNotifications_Default_ReturnsFalse()
        {
            var model = new AdminPlusStatus()
            {
                Success = false
            };

            _adminPlusNotificationsService.SetArchiveNotification(Arg.Any<string>()).ReturnsForAnyArgs(model);

            var result = _notificationsService.SetArchiveNotification(string.Empty);

            Assert.False(result.Success);
        }

        private static AdminPlusNotificationsModel CreateAdminPlusNotificationsModel()
        {
            return new AdminPlusNotificationsModel()
            {
                AdminPlusItems = new List<AdminPlusNotificationsItem>()
                {
                    new AdminPlusNotificationsItem
                    {
                        SiteCode = "D001",
                        Notifications = new List<AdminPlusNotification>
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
                        Notifications = new List<AdminPlusNotification>
                        {
                            new AdminPlusNotification()
                            {
                                Id = 2,
                                Message = "",
                                ActionUrl = "",
                                Action = false
                            }
                        }
                    }
                }
            };
        }

        private static Item CreateItem(Db db, string itemName, string title, ID developmentId, ID developmentTitleId)
        {
            
            var dbItem = new DbItem(itemName, developmentId)
            {
                new DbField("Title", developmentTitleId)
                {
                    Value = title
                }

            };

            db.Add(dbItem);
            return db.GetItem(dbItem.ID);
        }
    }
}
