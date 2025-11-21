using Sitecore.Abstractions;
using Sitecore.Data.Items;
using Sitecore.Resources.Media;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web;

namespace BG.Foundation.BumbleBeeScSettings.Services
{
    public class CustomMediaServiceProvider : BaseMediaManager
    {
        private readonly BaseMediaManager _mediaManager;

        public CustomMediaServiceProvider(BaseMediaManager baseMediaManager)
        {
            _mediaManager = baseMediaManager;
        }

        [ExcludeFromCodeCoverage]
        public override MediaCache Cache { get => _mediaManager.Cache; set => _mediaManager.Cache = value; }
        [ExcludeFromCodeCoverage]
        public override MediaConfig Config { get => _mediaManager.Config; set => _mediaManager.Config = value; }
        [ExcludeFromCodeCoverage]
        public override MediaCreator Creator { get => _mediaManager.Creator; set => _mediaManager.Creator = value; }
        [ExcludeFromCodeCoverage]
        public override ImageEffects Effects { get => _mediaManager.Effects; set => _mediaManager.Effects = value; }

        [ExcludeFromCodeCoverage]
        public override string MediaLinkPrefix => _mediaManager.MediaLinkPrefix;

        [ExcludeFromCodeCoverage]
        public override MimeResolver MimeResolver { get => _mediaManager.MimeResolver; set => _mediaManager.MimeResolver = value; }

        public override string GetMediaUrl(MediaItem item)
        {
            var site = Sitecore.Context.Site;
            return CustomMediaUrl(site?.Name, site?.HostName, item);
        }

        public override string GetMediaUrl(MediaItem item, MediaUrlOptions options)
        {
            var site = Sitecore.Context.Site;
            return CustomMediaUrl(site?.Name, site?.HostName, item, options);
        }

        [ExcludeFromCodeCoverage]
        public override Media GetMedia(MediaItem item)
        {
            return _mediaManager.GetMedia(item);
        }

        [ExcludeFromCodeCoverage]
        public override Media GetMedia(MediaUri mediaUri)
        {
            return _mediaManager.GetMedia(mediaUri);
        }

        [ExcludeFromCodeCoverage]
        public override bool HasMediaContent(Item item)
        {
            return _mediaManager.HasMediaContent(item);
        }

        [ExcludeFromCodeCoverage]
        public override string GetThumbnailUrl(MediaItem item)
        {
            return _mediaManager.GetThumbnailUrl(item);
        }

        [ExcludeFromCodeCoverage]
        public override bool IsMediaRequest(HttpRequest httpRequest)
        {
            return _mediaManager.IsMediaRequest(httpRequest);
        }

        [ExcludeFromCodeCoverage]
        public override bool IsMediaUrl(string url)
        {
            return _mediaManager.IsMediaUrl(url);
        }

        [ExcludeFromCodeCoverage]
        public override MediaRequest ParseMediaRequest(HttpRequest request)
        {
            return _mediaManager.ParseMediaRequest(request);
        }

        private string CustomMediaUrl(string siteName, string hostName, Item item, MediaUrlOptions options = null)
        {
            var defaultMediaUrl = options != null ? _mediaManager.GetMediaUrl(item, options) : _mediaManager.GetMediaUrl(item);

            if (Sitecore.Context.PageMode.IsPreview || Sitecore.Context.PageMode.IsExperienceEditor)
            {
                return defaultMediaUrl;
            }

            if (siteName != Constants.SiteData.SiteName && siteName != Constants.SiteData.PreviewSiteName && !string.IsNullOrWhiteSpace(hostName))
            {
                var builder = new UriBuilder(defaultMediaUrl)
                {
                    Host = hostName
                };
                return builder.Uri.ToString();
            }

            return defaultMediaUrl;
        }
    }
}