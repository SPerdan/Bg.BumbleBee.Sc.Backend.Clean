using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace BG.Foundation.ExternalWebAPI.Tests.Handlers
{
    public class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _fakeResponse;
        public bool ThrowException { get; set; } = false;

        public FakeHttpMessageHandler(HttpResponseMessage responseMessage)
        {
            _fakeResponse = responseMessage;
        }

        public virtual HttpResponseMessage Send(HttpRequestMessage request)
        {
            return _fakeResponse;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (ThrowException)
            {
                throw new HttpRequestException();
            }

            return Task.FromResult(Send(request));
        }
    }
}
