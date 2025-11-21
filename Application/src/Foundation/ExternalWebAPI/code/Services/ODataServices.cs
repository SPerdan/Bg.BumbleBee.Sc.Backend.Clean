using BG.Foundation.ExternalWebAPI.Attributes;
using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.ExternalWebAPI.Resolvers;
using BG.Foundation.SessionManager.Services;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public class ODataServices<TEntity> : IODataServices<TEntity>
    {
        private readonly IODataRepository _repository;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly Dictionary<string, List<string>> _formattedValueHeaders = new Dictionary<string, List<string>>
        {
            { "Prefer", new List<string>
                { "odata.include-annotations=\"*\"" }
            }
        };

        public ODataServices(IODataRepository repository, ISessionManagerService operationStatus)
        {
            _repository = repository;
            _sessionManagerService = operationStatus;
        }

        public TEntity Load(string entityId)
        {
            var entity = AttributesExtensions.GetEntityName<TEntity, DynamicsEntityReferenceAttribute>();
            var selectQuery = AttributesExtensions.GetEntityJsonProperty<TEntity>();
            var requestUrl = new StringBuilder();
            if (!string.IsNullOrEmpty(entity))
            {
                requestUrl.Append($"{entity}({entityId})");
            }

            if (selectQuery.Any())
            {
                requestUrl.Append($"?$select={string.Join(",", selectQuery)}");
            }

            return _repository.Get<TEntity>(requestUrl.ToString(), _formattedValueHeaders);
        }

        public void Update(TEntity entity, string entityId)
        {
            var entityUrl = AttributesExtensions.GetEntityName<TEntity, DynamicsEntityReferenceAttribute>();

            var requestUrl = new StringBuilder();
            if (!string.IsNullOrEmpty(entityUrl))
            {
                requestUrl.Append($"{entityUrl}({entityId})");
            }

            var updateObject = JToken.FromObject(entity, new Newtonsoft.Json.JsonSerializer { ContractResolver = new JsonPropertiesResolver() });

            _repository.Patch(requestUrl.ToString(), updateObject);
        }
        public void SetSessionProfile(string entityId)
        {
            var result = Load(entityId);
            _sessionManagerService.SetSessionValue(ref result, Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);
        }

        ~ODataServices()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            _repository.Dispose();
        }
    }
}