
namespace BG.Foundation.SessionManager.Services
{
    public interface ISessionManagerService
    {
        T GetSessionValue<T>(string sessionKey, bool remove = false);
        T GetApplicationValue<T>(string applicationKey, bool remove = false);
        string GetPositiveMessage();
        string GetNegativeMessage();
        void SetSessionValue<T>(ref T model, string sessionKey);
        void SetApplicationValue<T>(ref T model, string applicationKey);
        void RemoveSessionValue(string sessionKey);
        void RemoveApplicationValue(string applicationKey);
        void SetFeedbackMessageSession(bool isPositive = true);
        void Clear();
        void Abandon();
    }
}
