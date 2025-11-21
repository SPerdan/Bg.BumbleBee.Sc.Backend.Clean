using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Repositories
{
    public interface IODataRepository : IDisposable
    {
        void Patch(string path, object body, Dictionary<string, List<string>> headers = null);
        T Get<T>(string path, Dictionary<string, List<string>> headers = null);
        void Put(string path, JObject metadataItem, bool mergeLabels);
        void Put(string path, string property, string value);
    }
}
