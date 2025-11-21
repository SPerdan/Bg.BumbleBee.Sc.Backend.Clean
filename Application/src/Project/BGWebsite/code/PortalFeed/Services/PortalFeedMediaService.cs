using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.PageContent;
using BG.Feature.PageContent.Services;
using BG.Feature.PortalFeed.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Project.BGWebsite.PortalFeed.Models;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Project.BGWebsite.PortalFeed.Services
{
    public class PortalFeedMediaService : IPortalFeedMediaService
    {
        private readonly IPropertiesService _propertiesService;
        private readonly IBaseSitecoreRepository _baseSitecoreRepository;
        private readonly IPropertyFloorPlanService _propertyFloorPlanService;
        private readonly IMediaItemExtensions _mediaItemExtensions;

        public PortalFeedMediaService(IPropertiesService propertiesService, IBaseSitecoreRepository baseSitecoreRepository, IPropertyFloorPlanService propertyFloorPlanService, IMediaItemExtensions mediaItemExtensions)
        {
            _propertiesService = propertiesService;
            _baseSitecoreRepository = baseSitecoreRepository;
            _propertyFloorPlanService = propertyFloorPlanService;
            _mediaItemExtensions = mediaItemExtensions;
        }

        public IEnumerable<PortalFeedMedia> GetPropertyMediaItems(Item developmentItem, PropertyItem propertyItem, ref List<PortalFeedMedia> mediaItems, MediaItem developmentHeader)
        {
            try
            {
                var propertyMediaItems = new List<MediaItem>();
                var propertyFeedMediaItems = new List<PortalFeedMedia>();
                List<ID> headerImageIdList = new List<ID>();

                var carouselData = _propertiesService.GetPortalFeedPropertyHeader(propertyItem.PropertyId);

                if (carouselData != null && carouselData.Any())
                {
                    var imageSlides = carouselData.Select(x => _mediaItemExtensions.GetMediaItemForImageField(x, Feature.PageContent.Templates.ImageCarouselSlide.Fields.Image)).Where(x => x != null);
                    if (imageSlides != null)
                    {
                        imageSlides.ToList().ForEach(f => headerImageIdList.Add(f.ID));
                        propertyMediaItems.AddRange(imageSlides);
                    }
                }
                else if (developmentHeader != null)
                {
                    propertyMediaItems.Add(developmentHeader);
                }

                var floorPlanImages = _propertyFloorPlanService.GetPropertyFloorPlanImages(propertyItem.PropertyId);
                propertyMediaItems.AddRange(floorPlanImages);              
             
                foreach (var propertyMediaItem in propertyMediaItems.Select((value, i) => new { i, value }))
                {
                    var portalFeedMediaItem = mediaItems.FirstOrDefault(x => x.MediaItem.ID == propertyMediaItem.value.ID);

                    if (portalFeedMediaItem == null || headerImageIdList.Contains(propertyMediaItem.value.ID))
                    {
                        portalFeedMediaItem = new PortalFeedMedia()
                        {
                            MediaItem = propertyMediaItem.value,
                            Filename = $"property_{propertyItem.PropertyId.Guid:N}_{propertyMediaItem.i + 1}.{propertyMediaItem.value.Extension}",
                            Caption = $"{developmentItem.Name}, {propertyMediaItem.value.Alt}",
                            Type = GetMediaType(propertyMediaItem.value.Name, propertyMediaItem.value.MimeType)
                        };

                        mediaItems.Add(portalFeedMediaItem);
                    }

                    propertyFeedMediaItems.Add(portalFeedMediaItem);
                }

                return propertyFeedMediaItems;
            }
            catch (Exception ex)
            {
                Log.Error($"Portal Feed - Unable to retrieve media for property of development {developmentItem?.Name} with development id {developmentItem?.ID} and property id {propertyItem?.PropertyId}", ex, this);
                return Enumerable.Empty<PortalFeedMedia>();
            }
        }

        public IEnumerable<PortalFeedMedia> GetDevelopmentMediaItems(Item developmentItem, PortalFeedBuilderSettings portalFeedBuilderSettings, ref List<PortalFeedMedia> mediaItems, out MediaItem developmentHeader)
        {
            developmentHeader = null;
            try
            {
                var developmentsMediaItems = new List<MediaItem>();
                var developmentPortalFeedMediaItems = new List<PortalFeedMedia>();

                var developmentGalleryMediaItems = GetDevelopmentGalleryMediaItems(developmentItem, portalFeedBuilderSettings.MaximumNumberOfImagesPerDevelopment);

                developmentsMediaItems.AddRange(developmentGalleryMediaItems);

                developmentPortalFeedMediaItems.AddRange(
                    developmentsMediaItems.Select((value, i) => new { i, value })
                        .Select(developmentsMediaItem => new PortalFeedMedia()
                        {
                            MediaItem = developmentsMediaItem.value,
                            Filename = $"dev_{developmentItem.ID.Guid:N}_gallery_{developmentsMediaItem.i + 1}.{developmentsMediaItem.value.Extension}",
                            Caption = $"{developmentItem.Name}, {developmentsMediaItem.value.Alt}",
                            Type = developmentsMediaItem.value.MimeType
                        }));

                if (developmentsMediaItems.Any())
                {
                    developmentHeader = developmentsMediaItems[0];
                }

                mediaItems.AddRange(developmentPortalFeedMediaItems.Where(w => w.MediaItem != null));

                return developmentPortalFeedMediaItems;
            }
            catch (Exception ex)
            {
                Log.Error($"Portal Feed - Unable to retrieve media for development {developmentItem?.Name} with id {developmentItem?.ID}", ex, this);
                return Enumerable.Empty<PortalFeedMedia>();
            }
        }

        private string GetMediaType(string name, string mimeType)
        {
            if(name.Replace(Constants.PortalFeedData.Dash, String.Empty).ToLower().Contains(Constants.PortalFeedData.Sitemap))
            {
                return Constants.PortalFeedData.Sitemap;
            }

            if(name.ToLower().Contains(Constants.PortalFeedData.Floorplan))
            {
                return Constants.PortalFeedData.Floorplan;
            }

            return mimeType;
        }

        private IEnumerable<MediaItem> GetDevelopmentGalleryMediaItems(Item developmentItem, int count)
        {
            try
            {
                var mediaItems = new List<MediaItem>();

                var developmentRenderings = _baseSitecoreRepository.GetRenderings(developmentItem);
                if (developmentRenderings == null)
                {
                    return mediaItems;
                }

                foreach (var gallery in GetGalleryByDevelopmentItem(developmentItem))
                {
                    var categories = GetGallerySubItems(gallery, Templates.Gallery.Fields.Categories, Templates.GalleryCategory.ID);
                    foreach (var category in categories)
                    {
                        var sliders = GetGallerySubItems(category, Templates.GalleryCategory.Fields.Sliders, Templates.GallerySlider.ID);
                        foreach (var slider in sliders)
                        {
                            AddMediaFromDevelopmentGallerySlide(slider, count, ref mediaItems);
                        }
                    }
                }

                return mediaItems.Take(count);
            }
            catch (Exception ex)
            {
                Log.Error($"Portal Feed - Unable to retrieve media from gallery component for development {developmentItem?.Name} with id {developmentItem?.ID}", ex, this);
                return Enumerable.Empty<MediaItem>();
            }
        }

        private List<Item> GetGallerySubItems(Item item, ID id, ID templateId)
        {
            var list = new List<Item>();
            if (!string.IsNullOrWhiteSpace(item[id]))
            {
                foreach (var str in item[id].Split('|'))
                {
                    if (ID.TryParse(str, out var itemId))
                    { 
                        var listItem = _baseSitecoreRepository.GetItem(itemId);
                        if (listItem != null && listItem.TemplateID == templateId)
                        {
                            list.Add(listItem);
                        }
                    }
                }
            }
            return list;
        }

        private List<Item> GetGalleryByDevelopmentItem(Item developmentItem)
        {
            var list = new List<Item>();

            var developmentRenderings = _baseSitecoreRepository.GetRenderings(developmentItem);
            if (developmentRenderings == null)
            {
                return list;
            }

            var galleries = developmentRenderings.Where(x => x.RenderingID == Renderings.RenderingItems.GalleryRenderingId);
            foreach (var gallery in galleries)
            {
                var galleryItem = _baseSitecoreRepository.GetItem(new ID(gallery.Settings.DataSource));
                if (galleryItem != null && galleryItem.TemplateID == Templates.Gallery.ID)
                {
                    list.Add(galleryItem);
                }
            }
            return list;
        }

        private void AddMediaFromDevelopmentGallerySlide(Item slide, int count, ref List<MediaItem> mediaItems)
        {
            if (mediaItems.Count >= count)
            {
                return;
            }

            var items = ItemExtensions.GetMultilistItems(slide, Feature.PageContent.Templates.GallerySlider.Fields.Items);

            foreach (var item in items)
            {
                if (mediaItems.Count >= count)
                {
                    break;
                }

                if (item.TemplateID == Feature.PageContent.Templates.OneImageRow.ID)
                {
                    AddMediaFromOneImageRow(item, ref mediaItems);
                }
                else if (item.TemplateID == Feature.PageContent.Templates.TwoImagesRows.ID)
                {
                    AddMediaFromTwoImageRows(item, ref mediaItems);
                }
            }
        }

        private void AddMediaFromTwoImageRows(Item item, ref List<MediaItem> mediaItems)
        {
            var topImage = _mediaItemExtensions.GetMediaItemForImageField(item, BG.Feature.PageContent.Templates.TwoImagesRows.Fields.TopImage);

            if (topImage != null)
            {
                mediaItems.Add(topImage);
            }

            var bottomImage = _mediaItemExtensions.GetMediaItemForImageField(item, Feature.PageContent.Templates.TwoImagesRows.Fields.BottomImage);

            if (bottomImage != null)
            {
                mediaItems.Add(bottomImage);
            }
        }

        private void AddMediaFromOneImageRow(Item item, ref List<MediaItem> mediaItems)
        {
            var image = _mediaItemExtensions.GetMediaItemForImageField(item, Feature.PageContent.Templates.OneImageRow.Fields.Image);

            if (image != null)
            {
                mediaItems.Add(image);
            }
        }
    }
}