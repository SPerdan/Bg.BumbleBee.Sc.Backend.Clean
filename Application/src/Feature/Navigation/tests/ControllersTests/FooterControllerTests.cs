using BG.Feature.Navigation.Controllers;
using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System.Collections.Generic;
using Sitecore.Data.Items;
using Xunit;

namespace BG.Feature.Navigation.Tests.ControllersTests
{
    public class FooterControllerTests
    {
        private readonly Item _footerSettingsItem;
        private readonly INavigationService _substituteNavigationService;

        public FooterControllerTests()
        {
            var dbItem = new DbItem("Test Item", ID.NewID);
            var db = new Db() { dbItem };
            _footerSettingsItem = db.GetItem(dbItem.ID);

            _substituteNavigationService = Substitute.For<INavigationService>();
        }
        
        [Fact]
        public void GetFooter_Default_ResponseNotNull()
        {
            // setup substitutes

            var footerController = new FooterController(_substituteNavigationService);

            // Act
            var result = footerController.GetFooter();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetFooterNavigation_Default_ResponseNotNull()
        {
            // Arrange
            // setup substitutes
            _substituteNavigationService.GetPrimaryMenu().Returns(new List<TopNavigationElementModel>());

            var footerController = new FooterController(_substituteNavigationService);

            // Act
            var result = footerController.GetFooterNavigation();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetFooterSocialLinks_Default_ResponseNotNull()
        {
            // Arrange
            // setup substitutes

            var footerController = new FooterController(_substituteNavigationService);

            // Act
            var result = footerController.GetFooterSocialLinks();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetFooterMicrosite_Default_ResponseNotNull()
        {
            // Arrange
            // setup substitutes

            var footerController = new FooterController(_substituteNavigationService);

            // Act
            var result = footerController.GetFooterMicrosite();

            // Assert
            Assert.NotNull(result);
        }
    }
}
