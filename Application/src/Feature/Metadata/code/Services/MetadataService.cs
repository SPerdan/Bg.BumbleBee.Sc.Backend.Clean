using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Fields;
using Sitecore.Resources.Media;
using System.Collections.Generic;
using Sitecore.Data.Items;
using Sitecore.Data;
using BG.Foundation.QueryStringsManager.Utils;
using System.Linq;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.Common.Services;

namespace BG.Feature.Metadata.Services
{
    public class MetadataService : IMetadataService
    {
        private readonly IBaseSitecoreRepository _baseSitecoreRepository;

        private readonly bool _isProperty = Sitecore.Context.Item.TemplateID == Templates.Pages.PropertyPage.ID;
        private readonly bool _isDevelopmentOrPhase = Sitecore.Context.Item.TemplateID == Templates.Pages.PhasePage.ID || Sitecore.Context.Item.TemplateID == Templates.Pages.DevelopmentPage.ID;

        private readonly Item _item;
        private readonly Item _settingsItem;
        private readonly string _domainUrl;

        private readonly ID _developmentId;
        private readonly ID _propertyId;

        private readonly IPropertiesService _metadataPropertiesService;
        private readonly IPropertiesCommonService _propertiesCommonService;

        public MetadataService(IBaseSitecoreRepository baseSitecoreRepository, IPropertiesService metadataPropertiesService, IPropertiesCommonService propertiesCommonService)
        {
            _baseSitecoreRepository = baseSitecoreRepository;
            _metadataPropertiesService = metadataPropertiesService;
            _propertiesCommonService = propertiesCommonService;

            _item = Sitecore.Context.Item;
            _domainUrl = ItemExtensions.GetDomainUrlFromRoot();

            ShortID result;

            if (_isDevelopmentOrPhase && ShortID.TryParse(_item.ID.ToString(), out result))
            {
                _developmentId = result.ToID();
            }
            else if (ShortID.TryParse(QueryStringsHelper.RequestQueryString(BG.Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId), out result))
            {
                _developmentId = result.ToID();
            }

            if (ShortID.TryParse(QueryStringsHelper.RequestQueryString(BG.Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId), out result))
            {
                _propertyId = result.ToID();
            }

            _settingsItem = Sitecore.Context.Database.GetItem(Sitecore.Context.Site.ContentStartPath);
        }

        public Models.Metadata GetMetadata()
        {
            var ogTitle = GetTitle();
            return new Models.Metadata()
            {
                OgTitle = ogTitle,
                OgDescription = GetDescription(ogTitle),
                CanonicalLink = GetCanonicalUrl(),
                OgUrl = GetUrl(),
                OgImage = GetImage(),
                TwitterCard = GetTwitterCard(),
                TwitterImageAlt = GetTwitterImageAlt(ogTitle),
                OgSiteName = GetSettingsItem(Templates.WebsiteMetadata.Fields.OgSiteName),
                TwitterSite = GetSettingsItem(Templates.WebsiteMetadata.Fields.TwitterSiteName)
            };
        }

        #region Private Methods

        private string ReplaceSpaceWithHyphen(string str)
        {
            if (str != null)
                return str.Replace(" ", "-");
            else
                return string.Empty;
        }

        private string GetFirstImageUrlByDevelopmentId()
        {
            IEnumerable<Item> carouselImages;
            var developmentPage = _baseSitecoreRepository.GetItem(_developmentId);
            var developmentImageCarouselRendering = _baseSitecoreRepository.GetItemRendering(developmentPage, Templates.Renderings.ImageCarouselID);
            if (developmentImageCarouselRendering != null)
            {
                carouselImages = _baseSitecoreRepository.GetItemsByRendering(developmentImageCarouselRendering, Templates.ImageCarousel.Fields.ImageItems);
                if (carouselImages != null && carouselImages.Any())
                {
                    var firstCarouselItem = carouselImages.First();
                    ImageField firstCarouselItemImage = firstCarouselItem.Fields[Templates.ImageCarouselSlide.Fields.Image];
                    return firstCarouselItemImage != null && firstCarouselItemImage.MediaItem != null ? ReplaceSpaceWithHyphen(HashingUtils.ProtectAssetUrl(MediaItemHelper.GetMediaUrl(firstCarouselItemImage.MediaItem))) : string.Empty;
                }
            }
            return string.Empty;
        }

        private IEnumerable<Item> GetCarouselImageSlidesByDevelopmentIdAndPropertyId(ID developmentId, ID propertyId)
        {
            var propertyPage = _baseSitecoreRepository.GetItem(propertyId);
            var returnValues = new List<Item>();
            if (propertyPage == null || propertyPage.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return returnValues;
            }

            var developmentPage = _baseSitecoreRepository.GetItem(developmentId);
            if (developmentPage == null || developmentPage.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return returnValues;
            }

            var values = _propertiesCommonService.GetPropertyHeader(propertyPage);
            if (values.Any())
            {
                return values;
            }

            var developmentImageCarouselRendering = _baseSitecoreRepository.GetItemRendering(developmentPage, Templates.Renderings.ImageCarouselID);

            if (developmentImageCarouselRendering != null)
            {
                var carouselSlides = _baseSitecoreRepository.GetItemsByRendering(developmentImageCarouselRendering, Templates.ImageCarousel.Fields.ImageItems);
                if (carouselSlides != null)
                {
                    return carouselSlides;
                }
            }

            return returnValues;
        }

        private string GetTitle()
        {
            var ogTitle = _item[Templates.Metadata.Fields.OgTitle];
            if (_isProperty)
            {
                ogTitle = _metadataPropertiesService.GetPropertyDescription(_propertyId, _developmentId);
            }
            else if (_isDevelopmentOrPhase && string.IsNullOrWhiteSpace(ogTitle))
            {
                ogTitle = !string.IsNullOrWhiteSpace(_item.Fields[Templates.Metadata.Fields.BrowserTitle].Value) ? _item.Fields[Templates.Metadata.Fields.BrowserTitle].Value : "Berkeley Group";
            }
            return ogTitle;
        }

        private string GetDescription(string ogTitle)
        {
            var ogDescription = _item[Templates.Metadata.Fields.Description];
            if (_isProperty || (_isDevelopmentOrPhase && string.IsNullOrWhiteSpace(ogDescription)))
            {
                ogDescription = ogTitle;
            }
            return ogDescription;
        }

        private string GetCanonicalUrl()
        {
            return ItemExtensions.CanonicalLink(_domainUrl, _item, Templates.Metadata.Fields.CanonicalUrl);
        }

        private string GetUrl()
        {
            var linkFieldUrl = ReplaceSpaceWithHyphen(_item.LinkFieldUrl(Templates.Metadata.Fields.OgUrl));
            var ogUrl = string.Empty;
            if (!string.IsNullOrWhiteSpace(linkFieldUrl))
            {
                ogUrl = $"{(string.IsNullOrWhiteSpace(_domainUrl) ? string.Empty : _domainUrl)}{linkFieldUrl}";
            }

            var cannonicalUrl = GetCanonicalUrl();

            if (_isProperty && !string.IsNullOrWhiteSpace(cannonicalUrl))
            {
                ogUrl = cannonicalUrl;
            }
            else if (_isDevelopmentOrPhase && string.IsNullOrWhiteSpace(ogUrl))
            {
                ogUrl = cannonicalUrl;
            }
            return ogUrl;
        }

        private string GetImage()
        {
            string ogImage = string.Empty;

            if (_isProperty)
            {
                return GetFirstCarouselImageUrl();
            }
            else
            {
                ImageField image = _item.Fields[Templates.Metadata.Fields.OgImage];

                if (image != null && image.MediaItem != null)
                    ogImage = HashingUtils.ProtectAssetUrl(ReplaceSpaceWithHyphen(MediaItemHelper.GetMediaUrl(image.MediaItem)));

                if (string.IsNullOrWhiteSpace(ogImage) && _item.TemplateID == Templates.NewsArticle.ID)
                {
                    ogImage = GetNewsArticleImageUrl();
                }

                if (_isDevelopmentOrPhase && string.IsNullOrWhiteSpace(ogImage))
                {
                    ogImage = GetFirstImageUrlByDevelopmentId();
                }
            }

            return ogImage;
        }

        private string GetFirstCarouselImageUrl()
        {
            var firstCarouselImageUrl = string.Empty;
            if (_developmentId != ID.Null && _propertyId != ID.Null)
            {
                var carouselImages = GetCarouselImageSlidesByDevelopmentIdAndPropertyId(_developmentId, _propertyId);
                if (carouselImages != null && carouselImages.Any())
                {
                    var firstCarouselItem = carouselImages.First();
                    ImageField firstCarouselItemImage = firstCarouselItem.Fields[Templates.ImageCarouselSlide.Fields.Image];
                    if (firstCarouselItemImage != null && firstCarouselItemImage.MediaItem != null)
                        firstCarouselImageUrl = ReplaceSpaceWithHyphen(HashingUtils.ProtectAssetUrl(MediaItemHelper.GetMediaUrl(firstCarouselItemImage.MediaItem)));
                }
            }
            return firstCarouselImageUrl;
        }

        private string GetNewsArticleImageUrl()
        {
            ImageField articleImage = _item.Fields[Templates.NewsArticle.Fields.ImageRequired];
            var image = string.Empty;
            if (articleImage != null && articleImage.MediaItem != null)
                image = $"{(string.IsNullOrWhiteSpace(_domainUrl) ? string.Empty : _domainUrl)}{ReplaceSpaceWithHyphen(HashingUtils.ProtectAssetUrl(MediaItemHelper.GetMediaUrl(articleImage.MediaItem)))}";
            return image;
        }

        private string GetTwitterCard()
        {
            // Populate Twitter Card (property only)
            string twitterCard;
            var twitterCardItem = _item[Templates.Metadata.Fields.TwitterCard];
            twitterCard = !string.IsNullOrWhiteSpace(twitterCardItem) ? Sitecore.Context.Database.GetItem(twitterCardItem)?.Fields["Value"]?.Value : string.Empty;

            if (_isProperty && _developmentId != ID.Null)
            {
                var developmentPageSitecoreItem = GetDevelopmentPageSitecoreItem();
                if (developmentPageSitecoreItem != null)
                {
                    var developmentTwitterCardItem = developmentPageSitecoreItem[Templates.Metadata.Fields.TwitterCard];

                    if (!string.IsNullOrWhiteSpace(developmentTwitterCardItem))
                        twitterCard = Sitecore.Context.Database.GetItem(developmentTwitterCardItem).Fields["Value"].Value;
                    else
                        twitterCard = "summary_large_image";
                }
            }
            return twitterCard;
        }

        private string GetTwitterImageAlt(string ogTitle)
        {
            // Populate Twitter Image Alt
            string twitterImageAlt = string.Empty;

            if (_isProperty)
            {
                var developmentPageSitecoreItem = GetDevelopmentPageSitecoreItem();
                if (developmentPageSitecoreItem != null)
                {
                    twitterImageAlt = developmentPageSitecoreItem[Templates.Metadata.Fields.TwitterImageAlt];
                }
            }
            else
            {
                twitterImageAlt = _item[Templates.Metadata.Fields.TwitterImageAlt];
            }

            if (string.IsNullOrWhiteSpace(twitterImageAlt))
            {
                twitterImageAlt = ogTitle;
            }

            return twitterImageAlt;
        }

        private Item GetDevelopmentPageSitecoreItem()
        {
            return _baseSitecoreRepository.GetItem(_developmentId);
        }

        private string GetSettingsItem(ID id)
        {
            var settingsItemValue = string.Empty;
            if (_settingsItem != null)
            {
                settingsItemValue = _settingsItem[id];
            }
            return settingsItemValue;
        }

        #endregion
    }
}