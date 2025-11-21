using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Repositories;

namespace BG.Foundation.SessionManager.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        private readonly ISessionManagerRepository _operationStatusRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public SessionManagerService(ISessionManagerRepository operationStatusRepository, IDictionaryExtensions dictionaryExtensions)
        {
            _operationStatusRepository = operationStatusRepository;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public T GetSessionValue<T>(string sessionKey, bool remove = false)
        {
            T sessionValue = _operationStatusRepository.GetSessionValues<T>(sessionKey);
            if (remove)
            {
                _operationStatusRepository.RemoveSessionValue(sessionKey);
            }
            return sessionValue;
        }

        public string GetPositiveMessage()
        {
            return _dictionaryExtensions.Dictionary(Constants.FeedbackMessages.PositiveFeedback,
                    Constants.FeedbackMessages.PositiveFeedbackDefaultText);
        }

        public string GetNegativeMessage()
        {
            return _dictionaryExtensions.Dictionary(Constants.FeedbackMessages.NegativeFeedback,
                Constants.FeedbackMessages.NegativeFeedbackDefaultText);
        }

        public void SetSessionValue<T>(ref T model, string sessionKey)
        {
            _operationStatusRepository.SetSessionObject(ref model, sessionKey);
        }

        public void RemoveSessionValue(string sessionKey)
        {
            _operationStatusRepository.RemoveSessionValue(sessionKey);
        }

        public void SetFeedbackMessageSession(bool isPositive = true)
        {
            var model = new OperationStatus();

            if (isPositive)
            {
                model.Message = GetPositiveMessage();
                model.Status = Constants.StatusMessages.Success;
            }
            else
            {
                model.Message = GetNegativeMessage();
                model.Status = Constants.StatusMessages.Failure;
            }

            SetSessionValue(ref model, Constants.SessionKeys.OperationStatusKey);
        }

        public void Clear()
        {
            _operationStatusRepository.Clear();
        }

        public void Abandon()
        {
            _operationStatusRepository.Abandon();
        }

        public T GetApplicationValue<T>(string applicationKey, bool remove = false)
        {
            T sessionValue = _operationStatusRepository.GetApplicationValues<T>(applicationKey);
            if (remove)
            {
                _operationStatusRepository.RemoveApplicationValue(applicationKey);
            }
            return sessionValue;
        }

        public void SetApplicationValue<T>(ref T model, string applicationKey)
        {
            _operationStatusRepository.SetApplicationObject(ref model, applicationKey);
        }

        public void RemoveApplicationValue(string applicationKey)
        {
            _operationStatusRepository.RemoveApplicationValue(applicationKey);
        }
    }
}