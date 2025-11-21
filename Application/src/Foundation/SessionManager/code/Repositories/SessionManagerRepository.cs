using static System.Web.HttpContext;

namespace BG.Foundation.SessionManager.Repositories
{
    public class SessionManagerRepository : ISessionManagerRepository
    {
        public T GetSessionValues<T>(string sessionKey)
        {
            if (Current.Session == null || Current.Session[sessionKey] == null)
            {
                return default(T);
            }

            var sessionValue = (T)Current.Session[sessionKey];

            return sessionValue;
        }

        public void RemoveSessionValue(string sessionKey)
        {
            if (Current?.Session[sessionKey] == null)
            {
                return;
            }
            Current.Session[sessionKey] = null;
        }

        public void SetSessionObject<T>(ref T model, string sessionKey)
        {
            if (Current?.Session[sessionKey] != null)
            {
                Current.Session.Remove(sessionKey);
            }

            Current?.Session.Add(sessionKey, model);
        }

        public void Clear()
        {
            Current?.Session.Clear();
        }

        public void Abandon()
        {
            Current?.Session.Abandon();
        }

        public T GetApplicationValues<T>(string applicationKey)
        {
            if (Current.Application == null || Current.Application[applicationKey] == null)
            {
                return default(T);
            }

            var applicationValue = (T)Current.Application[applicationKey];

            return applicationValue;
        }

        public void SetApplicationObject<T>(ref T model, string applicationKey)
        {
            if (Current?.Application[applicationKey] != null)
            {
                Current.Application.Remove(applicationKey);
            }

            Current?.Application.Add(applicationKey, model);
        }

        public void RemoveApplicationValue(string applicationKey)
        {
            if (Current?.Application[applicationKey] == null)
            {
                return;
            }
            Current.Application[applicationKey] = null;
        }
    }
}