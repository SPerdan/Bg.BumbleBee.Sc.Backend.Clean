using Polly;
using System.Net.Http;

namespace BG.Foundation.ExternalWebAPI.Repositories
{
    public interface IConnectToDynamicsRepository
    {
        PolicyResult<HttpResponseMessage> PostRetry(HttpContent content);
    }
}
