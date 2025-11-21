using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IGenericApiHandlerService
    {
        T Get<T>(string path, Dictionary<string, string> requestParams, bool requestsAuth = true);
        T Post<T>(string path, object body, bool requestsAuth = true);
    }
}
