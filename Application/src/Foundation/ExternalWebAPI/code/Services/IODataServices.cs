using System;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IODataServices<TEntity> : IDisposable
    {
        TEntity Load(string entityId);
        void Update(TEntity entity, string entityId);
        void SetSessionProfile(string entityId);
    }
}
