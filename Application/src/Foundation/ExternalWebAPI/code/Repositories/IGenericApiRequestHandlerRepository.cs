using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Repositories
{
    public interface IGenericApiRequestHandlerRepository
    {
        T Get<T>(string path, Dictionary<string, string> requestParams, bool requestsAuth = true);
        T Post<T>(string path, object body, bool requestsAuth = true);
        string PostToAdminPlus<T>(string path, object body, bool requestsAuth = true, Dictionary<string, string> requestParams = null, bool hasParams = false);
    }
}
