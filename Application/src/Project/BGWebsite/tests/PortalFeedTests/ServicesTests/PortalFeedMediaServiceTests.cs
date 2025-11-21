using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.PageContent;
using BG.Feature.PageContent.Services;
using BG.Feature.PortalFeed.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Project.BGWebsite.PortalFeed.Models;
using BG.Project.BGWebsite.PortalFeed.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Layouts;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Project.BGWebsite.Tests.PortalFeedTests.ServicesTests
{
    public class PortalFeedMediaServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IPropertiesService _substitutePropertiesService;
        private readonly IBaseSitecoreRepository _substituteBaseSitecoreRepository;
        private readonly IPropertyFloorPlanService _substitutePropertyFloorPlanService;
        private readonly IMediaItemExtensions _substituteMediaItemExtensions;

        private readonly IPortalFeedMediaService _portalFeedMediaService;

        public PortalFeedMediaServiceTests()
        {
            _db = new Db();
            _substitutePropertiesService = Substitute.For<IPropertiesService>();
            _substituteBaseSitecoreRepository = Substitute.For<IBaseSitecoreRepository>();
            _substitutePropertyFloorPlanService = Substitute.For<IPropertyFloorPlanService>();
            _substituteMediaItemExtensions = Substitute.For<IMediaItemExtensions>();

            _portalFeedMediaService = new PortalFeedMediaService(_substitutePropertiesService,
                _substituteBaseSitecoreRepository, _substitutePropertyFloorPlanService, _substituteMediaItemExtensions);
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
        public void GetPropertyMediaItems_Default_ThrowsException()
        {
            // Arrange
            _substitutePropertiesService.GetImageCarouselData(Arg.Any<ID>(), Arg.Any<ID>()).Throws(new Exception());

            var mediaItems = new List<PortalFeedMedia>();

            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var devItem = _db.GetItem(dbItem.ID);

            var propItem = new PropertyItem();
            MediaItem developmentHeader = new MediaItem(devItem);

            // Act
            var result = _portalFeedMediaService.GetPropertyMediaItems(devItem, propItem, ref mediaItems, developmentHeader);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetDevelopmentMediaItems_GetDevelopmentGalleryMediaItems_ThrowsException()
        {
            // Arrange
            _substituteBaseSitecoreRepository.GetRenderings(Arg.Any<Item>()).Throws(new Exception());

            var mediaItems = new List<PortalFeedMedia>();
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 20 };

            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var devItem = _db.GetItem(dbItem.ID);
            MediaItem developmentHeader;

            // Act
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(devItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetDevelopmentHeaderComponentMediaItem_ThrowsException()
        {
            // Arrange
            var developmentItem = CreateDevelopmentItem();
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 20 };
            MediaItem developmentHeader;

            //Substitutes
            _substituteBaseSitecoreRepository.GetItemRendering(developmentItem, Arg.Any<ID>()).Throws(new Exception());

            // Act
            var mediaItems = new List<PortalFeedMedia>();
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            Assert.Empty(result);
            Assert.Empty(mediaItems);
        }

        [Fact]
        public void GetPropertyMediaItems_Default_ReturnsData()
        {
            // Arrange
            var mediaItems = new List<PortalFeedMedia>();

            var dbItem = new DbItem("DevItem", ID.NewID);
            _db.Add(dbItem);
            var devItem = _db.GetItem(dbItem.ID);
            var propId = new ID();

            var propItem = new PropertyItem()
            {
                PropertyId = propId
            };
            var dbMediaItem = new DbItem("CarouselMediaItem", ID.NewID);
            _db.Add(dbMediaItem);
            var item = _db.GetItem(dbMediaItem.ID);

            var dbMediaItemFloorPlan = new DbItem("FloorPlanMediaItem", ID.NewID, TemplateIDs.Image);
            _db.Add(dbMediaItemFloorPlan);

            var mediaItemFloorPlan = new MediaItem(_db.GetItem(dbMediaItemFloorPlan.ID))
            {
                Alt = "alt value"
            };

            var propImageCarousel = new List<Item> { item };
            _substitutePropertiesService.GetPortalFeedPropertyHeader(propId).Returns(propImageCarousel);
            _substitutePropertyFloorPlanService.GetPropertyFloorPlanImages(propId)
                .Returns(new List<MediaItem> { mediaItemFloorPlan });

            MediaItem developmentHeader = new MediaItem(devItem);

            // Act
            var result = _portalFeedMediaService.GetPropertyMediaItems(devItem, propItem, ref mediaItems, developmentHeader);

            // Assert
            Assert.Single(result);
        }

        [Fact]
        public void GetPropertyMediaItems_Default_ReturnsDataThatAlreadyExist()
        {
            // Arrange
            var mediaItems = new List<PortalFeedMedia>();

            var dbItem = new DbItem("DevItem", ID.NewID);
            _db.Add(dbItem);
            var devItem = _db.GetItem(dbItem.ID);
            var propId = new ID();

            var propItem = new PropertyItem()
            {
                PropertyId = propId
            };
            var dbMediaItem = new DbItem("CarouselMediaItem", ID.NewID);
            _db.Add(dbMediaItem);
            var item = _db.GetItem(dbMediaItem.ID);

            var dbMediaItemFloorPlan = new DbItem("FloorPlanMediaItem", ID.NewID, TemplateIDs.Image);
            _db.Add(dbMediaItemFloorPlan);
            mediaItems.Add(new PortalFeedMedia() { MediaItem = _db.GetItem(dbMediaItemFloorPlan.ID) });
            var mediaItemFloorPlan = new MediaItem(_db.GetItem(dbMediaItemFloorPlan.ID))
            {
                Alt = "alt value"
            };

            var propImageCarousel = new List<Item> { item };
            _substitutePropertiesService.GetPortalFeedPropertyHeader(propId).Returns(propImageCarousel);
            _substitutePropertyFloorPlanService.GetPropertyFloorPlanImages(propId)
                .Returns(new List<MediaItem> { mediaItemFloorPlan });

            MediaItem developmentHeader = new MediaItem(devItem);

            // Act
            var result = _portalFeedMediaService.GetPropertyMediaItems(devItem, propItem, ref mediaItems, developmentHeader);

            // Assert
            Assert.Single(result);
            Assert.Single(mediaItems);
        }

        [Theory]
        [InlineData("{7C56D144-1A6C-462A-9433-0113014C1D8F}")]
        [InlineData("{FBA20C41-DFE9-438E-AF2B-9FE815F3C14C}")]
        public void GetDevelopmentGalleryMediaItem_Default_ReturnsData(string typeImageRow)
        {
            // Arrange
            var developmentItem = CreateDevelopmentItem();
            var galleryRenderingReference = CreateGalleryRenderingReference(typeImageRow);
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 20 };
            MediaItem developmentHeader;

            //Substitutes
            _substituteBaseSitecoreRepository.GetRenderings(developmentItem).Returns(new List<RenderingReference> { galleryRenderingReference });

            // Act
            var mediaItems = new List<PortalFeedMedia>();
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            // Assert
            Assert.NotEmpty(result);
        }

        [Theory]
        [InlineData("{7C56D144-1A6C-462A-9433-0113014C1D8F}")]
        public void GetDevelopmentGalleryMediaItem_Default_ReturnsDataWhenMoreImagesAreAvailable(string typeImageRow)
        {
            // Arrange
            var developmentItem = CreateDevelopmentItem();
            var galleryRenderingReference = CreateGalleryRenderingReference(typeImageRow);
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 0 };
            MediaItem developmentHeader;

            //Substitutes
            _substituteBaseSitecoreRepository.GetRenderings(developmentItem).Returns(new List<RenderingReference> { galleryRenderingReference });

            // Act
            var mediaItems = new List<PortalFeedMedia>() { new PortalFeedMedia() };
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            // Assert
            Assert.Empty(result);
            Assert.Single(mediaItems);
        }


        [Theory]
        [InlineData("{7C56D144-1A6C-462A-9433-0113014C1D8F}")]
        public void GetDevelopmentGalleryMediaItem_Default_DataSourceNotSet(string typeImageRow)
        {
            // Arrange
            var developmentItem = CreateDevelopmentItem();
            var galleryRenderingReference = CreateGalleryRenderingReference(typeImageRow);
            galleryRenderingReference.Settings.DataSource = string.Empty;
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 0 };
            MediaItem developmentHeader;

            //Substitutes
            _substituteBaseSitecoreRepository.GetRenderings(developmentItem).Returns(new List<RenderingReference> { galleryRenderingReference });

            // Act
            var mediaItems = new List<PortalFeedMedia>();
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            // Assert
            Assert.Empty(result);
            Assert.Empty(mediaItems);
        }

        [Theory]
        [InlineData("{7C56D144-1A6C-462A-9433-0113014C1D8F}")]
        public void GetDevelopmentGalleryMediaItem_Default_NoSlidesAvailable(string typeImageRow)
        {
            // Arrange
            var developmentItem = CreateDevelopmentItem();
            var galleryRenderingReference = CreateGalleryRenderingReference(typeImageRow);
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 0 };
            MediaItem developmentHeader;

            //Substitutes
            _substituteBaseSitecoreRepository.GetRenderings(developmentItem).Returns(new List<RenderingReference> { galleryRenderingReference });
            _substituteBaseSitecoreRepository.GetItem(new ID(galleryRenderingReference.Settings.DataSource)).Returns(x => null);

            // Act
            var mediaItems = new List<PortalFeedMedia>();
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            // Assert
            Assert.Empty(result);
            Assert.Empty(mediaItems);
        }

        [Theory]
        [InlineData("{7C56D144-1A6C-462A-9433-0113014C1D8F}")]
        public void GetDevelopmentGalleryMediaItem_Default_ReturnsDataAndStopsWhenLimitReached(string typeImageRow)
        {
            // Arrange
            var developmentItem = CreateDevelopmentItem();
            var galleryRenderingReference = CreateGalleryRenderingReference(typeImageRow);
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 1 };
            MediaItem developmentHeader;

            //Substitutes
            _substituteBaseSitecoreRepository.GetRenderings(developmentItem).Returns(new List<RenderingReference> { galleryRenderingReference });

            // Act
            var mediaItems = new List<PortalFeedMedia>() { new PortalFeedMedia() };
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            // Assert
            Assert.Single(result);
            Assert.True(mediaItems.Count == 2);
        }

        [Fact]
        public void GetDevelopmentGalleryMediaItem_RenderingIsNull()
        {
            // Arrange
            var developmentItem = CreateDevelopmentItem();
            _substituteBaseSitecoreRepository.GetRenderings(developmentItem).Returns(x => null);
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 1 };
            MediaItem developmentHeader;

            // Act
            var mediaItems = new List<PortalFeedMedia>();
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            // Assert
            Assert.Empty(result);
            Assert.Empty(mediaItems);
        }

        [Theory]
        [InlineData("{7C56D144-1A6C-462A-9433-0113014C1D8F}")]
        [InlineData("{FBA20C41-DFE9-438E-AF2B-9FE815F3C14C}")]
        public void GetDevelopmentHeaderMediaItem_Default_ReturnsData(string typeImageRow)
        {
            // Arrange
            var developmentItem = CreateDevelopmentItem();
            var galleryRenderingReference = CreateGalleryRenderingReference(typeImageRow);
            var portalFeedBuilderSettings = new PortalFeedBuilderSettings() { MaximumNumberOfImagesPerDevelopment = 20 };
            MediaItem developmentHeader;

            List<RenderingReference> list = new List<RenderingReference>() { galleryRenderingReference };

            _substituteBaseSitecoreRepository.GetRenderings(developmentItem)
                .Returns(list);

            // Act
            var mediaItems = new List<PortalFeedMedia>();
            var result = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader);

            // Assert
            Assert.NotEmpty(result);
            Assert.NotEmpty(mediaItems);
        }

        private Item CreateDevelopmentItem()
        {
            var developmentDbItem = new DbItem("Development Item", ID.NewID);
            _db.Add(developmentDbItem);
            var developmentItem = _db.GetItem(developmentDbItem.ID);

            return developmentItem;
        }

        private RenderingReference CreateGalleryRenderingReference(string typeImageRow)
        {
            var renderingGalleryDbItem = new DbItem("Rendering Gallery Item", Renderings.RenderingItems.GalleryRenderingId);
            _db.Add(renderingGalleryDbItem);
            var renderingGalleryItem = _db.GetItem(renderingGalleryDbItem.ID);
            var developmentGallerySliderRenderingReference = new RenderingReference(new RenderingItem(renderingGalleryItem));
            var galleryDataSourceId = ID.NewID;
            developmentGallerySliderRenderingReference.Settings.DataSource = galleryDataSourceId.ToString();
            developmentGallerySliderRenderingReference.SetRendering(renderingGalleryDbItem.ID);

            // Set up slides
            var templateId = new ID(typeImageRow);
            var dbFieldTemplate = templateId == Feature.PageContent.Templates.OneImageRow.ID
                ? Feature.PageContent.Templates.OneImageRow.Fields.Image
                : Feature.PageContent.Templates.TwoImagesRows.Fields.TopImage;
            var gallerySlide1 = new DbItem("Slide", ID.NewID, templateId)
            {
                new DbField("One image", dbFieldTemplate)
            };
            _db.Add(gallerySlide1);
            var gallerySlide2 = new DbItem("Slide", ID.NewID, templateId)
            {
                new DbField("One image", dbFieldTemplate)
            };
            _db.Add(gallerySlide2);
            var items = $"{gallerySlide1.ID}|{gallerySlide2.ID}";

            // Set up the Gallery Category Slider Item
            var gallerySliderDbItem = new DbItem("Gallery Slider Item", ID.NewID, Templates.GallerySlider.ID)
            {
                new DbField(Templates.GallerySlider.Fields.Items)
                {
                    Value = items,
                    Type = "MultilistField"
                }
            };
            _db.Add(gallerySliderDbItem);

            // Set up the Gallery Category Item
            var galleryCategoryDbItem = new DbItem("Gallery Category Item", ID.NewID, Templates.GalleryCategory.ID)
            {
                new DbField(Templates.GalleryCategory.Fields.Sliders)
                {
                    Value = $"{gallerySliderDbItem.ID}",
                    Type = "MultilistField"
                }
            };
            _db.Add(galleryCategoryDbItem);

            // Set up the Gallery Item
            var galleryDbItem = new DbItem("Gallery Item", galleryDataSourceId, Templates.Gallery.ID)
            {
                new DbField(Templates.Gallery.Fields.Categories)
                {
                    Value = $"{galleryCategoryDbItem.ID}",
                    Type = "MultilistField"
                }
            };

            _db.Add(galleryDbItem);
            _substituteBaseSitecoreRepository.GetItem(galleryDataSourceId).Returns(_db.GetItem(galleryDataSourceId));
            _substituteBaseSitecoreRepository.GetItem(galleryCategoryDbItem.ID).Returns(_db.GetItem(galleryCategoryDbItem.ID));
            _substituteBaseSitecoreRepository.GetItem(gallerySliderDbItem.ID).Returns(_db.GetItem(gallerySliderDbItem.ID));
            _substituteBaseSitecoreRepository.GetItem(gallerySlide1.ID).Returns(_db.GetItem(gallerySlide1.ID));
            _substituteBaseSitecoreRepository.GetItem(gallerySlide2.ID).Returns(_db.GetItem(gallerySlide2.ID));
            _substituteMediaItemExtensions.GetMediaItemForImageField(Arg.Any<Item>(), Arg.Any<ID>()).Returns(new MediaItem(_db.GetItem(gallerySliderDbItem.ID)));
            return developmentGallerySliderRenderingReference;
        }
    }
}
