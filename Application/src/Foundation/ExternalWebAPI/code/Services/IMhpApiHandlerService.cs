using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IMhpApiHandlerService
    {
        T Get<T>(string path, Dictionary<string, string> requestParams, bool requestsAuth = true);
        AdminPlusStatus PostToAdminPlus<T>(string path, object body, bool requestsAuth = true,
            Dictionary<string, string> requestParams = null, bool hasParams = false);
    }
}
