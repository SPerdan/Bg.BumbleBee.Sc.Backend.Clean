using BG.Project.BGWebsite.Pipelines;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Sitecore;
using Sitecore.Abstractions;
using Sitecore.DependencyInjection;
using Sitecore.FakeDb;
using Sitecore.Resources.Media;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Project.BGWebsite.Tests.PipelinesTests
{
    public class MediaRequestHandlerErrorTests : Disposable
    {
        private Db _db;

        private BaseMediaManager _mediaManager;
        private IServiceScopeFactory _scopeFactory;
        private IServiceScope _scope;
        private IServiceProvider _serviceProvider;
        private IServiceCollection _serviceCollection;
        private HttpContext _httpContext;
        private static readonly string LocalUrl = $"{Domain}/{RootPath}";
        private const string Domain = "http://dev.berkeley.local";
        private const string RootPath = "-/media/Feature/PageContent/TwoColumnsCard/Berkeley-Group-New-Thumbanil-June-2019.ashx?h=329&w=585&hash=EF66C1A7CA14BC2A37805484FE4E9284";
        private const string WebDbName = "web";

        private void Setup()
        {
            _db = new Db(WebDbName);
            Context.Database = _db.Database;

            _serviceCollection = new ServiceCollection();
            new DefaultSitecoreServicesConfigurator().Configure(_serviceCollection);
            _mediaManager = Substitute.For<BaseMediaManager>();
            _serviceCollection.AddSingleton<BaseMediaManager>(_mediaManager);

            _httpContext = SetHttpContext(LocalUrl, string.Empty);
            _scopeFactory = _serviceCollection.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();
            _serviceProvider = ServiceLocator.ServiceProvider;
            _scope = _scopeFactory.CreateScope();

            ServiceLocator.SetServiceProvider(_scope.ServiceProvider);
        }

        private void Final()
        {
            ServiceLocator.SetServiceProvider(_serviceProvider);
            Dispose();
        }

        protected new void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _scope.Dispose();
                _db?.Dispose();
            }
        }

        [Fact]
        public void MediaRequestHandlerError_MediaRequest_IsProcessed()
        {
            Setup();
            _mediaManager.GetMedia(Arg.Any<MediaUri>()).Returns((Media)null);
            var mediaRequestHandlerError = Substitute.ForPartsOf<MediaRequestHandlerError>();
            mediaRequestHandlerError.When(x =>
                    x.ProcessBaseRequest(Arg.Any<HttpContext>(), Arg.Any<MediaRequest>(), Arg.Any<Media>()))
                .DoNotCallBase();
            mediaRequestHandlerError.ProcessRequest(_httpContext);

            Assert.NotNull(MediaManager.ParseMediaRequest(_httpContext.Request));
            Assert.Null(MediaManager.GetMedia(Substitute.For<MediaUri>()));
            Final();
        }

        [Fact]
        public void MediaRequestHandlerError_MediaRequest_IsNull()
        {
            Setup();
            _mediaManager.ParseMediaRequest(_httpContext.Request).Returns((MediaRequest)null);
            var mediaRequestHandlerError = Substitute.ForPartsOf<MediaRequestHandlerError>();
            mediaRequestHandlerError.When(x => x.ProcessBaseRequest(Arg.Any<HttpContext>(), Arg.Any<MediaRequest>(), Arg.Any<Media>())).DoNotCallBase();
            mediaRequestHandlerError.ProcessRequest(_httpContext);

            Assert.Null(MediaManager.ParseMediaRequest(_httpContext.Request));
            Final();
        }

        [Fact]
        public void MediaRequestHandlerError_MediaRequestMedia_IsNull()
        {
            Setup();
            var mediaRequest = Substitute.For<MediaRequest>();
            mediaRequest.MediaUri.Returns(Substitute.For<MediaUri>());
            _mediaManager.ParseMediaRequest(_httpContext.Request).Returns(mediaRequest);
            _mediaManager.GetMedia(Arg.Any<MediaUri>()).Returns((Media)null);

            var mediaRequestHandlerError = Substitute.ForPartsOf<MediaRequestHandlerError>();
            mediaRequestHandlerError.When(x => x.ProcessBaseRequest(Arg.Any<HttpContext>(), Arg.Any<MediaRequest>(), Arg.Any<Media>())).DoNotCallBase();
            mediaRequestHandlerError.ProcessRequest(_httpContext);
            mediaRequest = MediaManager.ParseMediaRequest(_httpContext.Request);

            Assert.NotNull(mediaRequest);
            Assert.Null(MediaManager.GetMedia(mediaRequest.MediaUri));
            Final();
        }

        [Fact]
        public void MediaRequestHandlerError_MediaRequestMedia_NotNull()
        {
            Setup();
            var mediaRequest = Substitute.For<MediaRequest>();
            mediaRequest.MediaUri.Returns(Substitute.For<MediaUri>());
            _mediaManager.ParseMediaRequest(_httpContext.Request).Returns(mediaRequest);
            _mediaManager.GetMedia(Arg.Any<MediaUri>()).Returns(Substitute.For<Media>());

            var mediaRequestHandlerError = Substitute.ForPartsOf<MediaRequestHandlerError>();
            mediaRequestHandlerError.When(x => x.ProcessBaseRequest(Arg.Any<HttpContext>(), Arg.Any<MediaRequest>(), Arg.Any<Media>())).DoNotCallBase();
            mediaRequestHandlerError.ProcessRequest(_httpContext);
            mediaRequest = MediaManager.ParseMediaRequest(_httpContext.Request);
            var media = MediaManager.GetMedia(mediaRequest.MediaUri);

            Assert.NotNull(mediaRequest);
            Assert.NotNull(media);
            Assert.NotNull(MediaManager.GetMedia(mediaRequest.MediaUri));
            Final();
        }

        private static HttpContext SetHttpContext(string url, string queryString)
        {
            var httpRequest = new HttpRequest(string.Empty, url, queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                },
                ContentType = "image/jpeg"
            };
            var httpResponse = new HttpResponse(new StringWriter());
            var httpContext = new HttpContext(httpRequest, httpResponse);
            HttpContext.Current = httpContext;

            return httpContext;
        }
    }
}
