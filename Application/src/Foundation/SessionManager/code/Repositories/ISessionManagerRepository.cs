namespace BG.Foundation.SessionManager.Repositories
{
    public interface ISessionManagerRepository
    {
        T GetSessionValues<T>(string sessionKey);
        T GetApplicationValues<T>(string applicationKey);

        void RemoveSessionValue(string sessionKey);
        void RemoveApplicationValue(string applicationKey);

        void SetSessionObject<T>(ref T model, string sessionKey);       
        void SetApplicationObject<T>(ref T model, string applicationKey);

        void Clear();
        void Abandon();
    }
}
