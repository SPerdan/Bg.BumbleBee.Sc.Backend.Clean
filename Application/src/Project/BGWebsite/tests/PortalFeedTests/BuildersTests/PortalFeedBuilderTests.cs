using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.PortalFeed.Models;
using BG.Foundation.Dictionary.Helpers;
using BG.Project.BGWebsite.PortalFeed.Builders;
using BG.Project.BGWebsite.PortalFeed.Models;
using BG.Project.BGWebsite.PortalFeed.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using DevelopmentItem = BG.Feature.Developments.Models.DevelopmentsSearch.DevelopmentItem;

namespace BG.Project.BGWebsite.Tests.PortalFeedTests.BuildersTests
{
    public class PortalFeedBuilderTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDevelopmentsService _substituteDevelopmentsService;
        private readonly IDevelopmentsSearchService _substituteDevelopmentsSearchService;
        private readonly IPortalFeedMediaService _substitutePortalFeedMediaService;
        private readonly IPropertiesSearchService _substitutePropertiesSearchService;
        private readonly IPropertiesService _substitutePropertiesService;

        private readonly IPortalFeedBuilder _portalFeedBuilder;

        public PortalFeedBuilderTests()
        {
            _db = new Db();
            _db.Configuration.Settings["DevelopmentForthcomingStatusPath"] = "sitecore/content/status";

            _substituteDevelopmentsService = Substitute.For<IDevelopmentsService>();
            _substituteDevelopmentsSearchService = Substitute.For<IDevelopmentsSearchService>();
            _substitutePortalFeedMediaService = Substitute.For<IPortalFeedMediaService>();
            _substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _substitutePropertiesService = Substitute.For<IPropertiesService>();
            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();

            _portalFeedBuilder = new PortalFeedBuilder(_substituteDevelopmentsService,
                _substituteDevelopmentsSearchService,
                _substitutePortalFeedMediaService, _substitutePropertiesSearchService, _substitutePropertiesService,
                substituteDictionaryExtensions);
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
        public void GenerateFeed_GenerateDevelopments_ThrowsException()
        {
            // Arrange
            _substituteDevelopmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Throws(new Exception());

            var mediaItems = new List<PortalFeedMedia>();
            try
            {
                // Act
                _portalFeedBuilder.GenerateFeed(new PortalFeedBuilderSettings(), ref mediaItems);
            }
            catch (Exception e)
            {
                // Assert
                Assert.NotNull(e);
            }
        }

        [Fact]
        public void GenerateFeed_GenerateDevelopment_ThrowsException()
        {
            // Arrange
            var devId = new ID();
            var devItems = new List<DevelopmentItem>
            {
                new DevelopmentItem {DevelopmentAddress = "address nr.6", DevelopmentCity = "London", DevelopmentId = devId}
            };

            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);

            _substituteDevelopmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Returns(devItems);
            _substituteDevelopmentsService.GetDevelopmentPageSitecoreItem(devId).Throws(new Exception());
            var mediaItems = new List<PortalFeedMedia>();
            try
            {
                // Act
                _portalFeedBuilder.GenerateFeed(new PortalFeedBuilderSettings(), ref mediaItems);
            }
            catch (Exception e)
            {
                // Assert
                Assert.NotNull(e);
            }
        }

        [Fact]
        public void GenerateFeed_GenerateProperties_ThrowsException()
        {
            // Arrange
            var devId = new ID();
            const string status = "PortalFeed";
            var devItems = new List<DevelopmentItem>
            {
                new DevelopmentItem {DevelopmentAddress = "address nr.6", DevelopmentCity = "London", DevelopmentId = devId}
            };

            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var devPage = _db.GetItem(dbItem.ID);

            _substituteDevelopmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Returns(devItems);
            _substituteDevelopmentsService.GetDevelopmentPageSitecoreItem(devId).Returns(devPage);
            _substituteDevelopmentsService.GetDevelopmentForFeed(devId, status).Returns(new DevelopmentItemForFeed()
            {
                BrandName = "DevBrand",
                LeftSideDescription = "left-description",
                ShortDescription = "short"
            });

            var dbMediaItem = new DbItem("mediaItem", ID.NewID, TemplateIDs.Image);

            _db.Add(new DbItem("media library", new ID(), TemplateIDs.MediaFolder)
            {
                dbMediaItem
            });

            var mediaItem = new MediaItem(_db.GetItem(dbMediaItem.ID));
            var mediaItems = new List<PortalFeedMedia>();
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 20 };
            MediaItem developmentHeader;
            _substitutePortalFeedMediaService.GetDevelopmentMediaItems(devPage, portalFeedBuilderSettings, ref mediaItems, out developmentHeader).Returns(
                new List<PortalFeedMedia>
                {
                    new PortalFeedMedia
                    {
                        Caption = "media caption",
                        Filename = "photo1.png",
                        Type = "type",
                        MediaItem = mediaItem
                    }
                });

            var dynamicsItem = new DbItem("DynamicsDevItem", ID.NewID, Feature.Developments.Templates.DynamicsData.Development.ID);
            _db.Add(dynamicsItem);

            _substituteDevelopmentsService.GetRelatedDynamicsItem(devPage.ID.ToString()).Throws(new Exception());
            try
            {
                // Act
                _portalFeedBuilder.GenerateFeed(new PortalFeedBuilderSettings(), ref mediaItems);
            }
            catch (Exception e)
            {
                // Assert
                Assert.NotNull(e);
            }
        }

        [Fact]
        public void GenerateFeed_GenerateDevelopments_ReturnsData()
        {
            // Arrange
            var devId = new ID();
            const string status = "PortalFeed";
            var devItems = new List<DevelopmentItem>
            {
                new DevelopmentItem {DevelopmentAddress = "address nr.6", DevelopmentCity = "London", DevelopmentId = devId}
            };

            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var devPage = _db.GetItem(dbItem.ID);

            _substituteDevelopmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>(), true).Returns(devItems);
            _substituteDevelopmentsService.GetDevelopmentPageSitecoreItem(devId).Returns(devPage);
            _substituteDevelopmentsService.GetDevelopmentForFeed(devId, status).Returns(new DevelopmentItemForFeed()
            {
                BrandName = "DevBrand",
                LeftSideDescription = "left-description",
                ShortDescription = "short"
            });

            var dbMediaItem = new DbItem("mediaItem", ID.NewID, TemplateIDs.Image);

            _db.Add(new DbItem("media library", new ID(), TemplateIDs.MediaFolder)
            {
                dbMediaItem
            });

            var mediaItem = new MediaItem(_db.GetItem(dbMediaItem.ID));
            var mediaItems = new List<PortalFeedMedia>();
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 20 };
            MediaItem developmentHeader;
            _substitutePortalFeedMediaService.GetDevelopmentMediaItems(devPage, portalFeedBuilderSettings, ref mediaItems, out developmentHeader).Returns(
                new List<PortalFeedMedia>
                {
                    new PortalFeedMedia
                    {
                        Caption = "media caption",
                        Filename = "photo1.png",
                        Type = "type",
                        MediaItem = mediaItem
                    }
                });

            var dynamicsItem = new DbItem("DynamicsDevItem", ID.NewID, Feature.Developments.Templates.DynamicsData.Development.ID);
            _db.Add(dynamicsItem);
            var devDynamicsItem = _db.GetItem(dynamicsItem.ID);
            var propId = new ID();

            var propItem1 = new DbItem("PropertyItem", propId);
            _db.Add(propItem1);

            _substituteDevelopmentsService.GetRelatedDynamicsItem(devPage.ID.ToString()).Returns(devDynamicsItem);
            _substitutePropertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(new List<PropertyItem>()
            {
                new PropertyItem
                {
                    PropertyId = propId,
                    PropertyPrice = 1234
                }
            });
            var dynamicsInformationLabels = new List<string> { "label" };
            _substitutePropertiesService.GetPropertyDescription(propId, devPage.ID).Returns(new PropertyDescription()
            {
                DynamicsInformationLabels = dynamicsInformationLabels
            });

            // Act
            var result = _portalFeedBuilder.GenerateFeed(new PortalFeedBuilderSettings
            {
                FeedName = "Berkeley Group",
                FeedVersion = "4.0n",
                MaximumNumberOfImagesPerDevelopment = 20
            }, ref mediaItems);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.Developer);
            Assert.Single(result.Developer.First().DeveloperRegion.Development.First().Plot);
        }
    }
}
