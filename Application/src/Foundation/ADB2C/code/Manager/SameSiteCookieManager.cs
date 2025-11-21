using Microsoft.Owin;
using Microsoft.Owin.Infrastructure;
using SameSiteMode = Microsoft.Owin.SameSiteMode;

namespace BG.Foundation.ADB2C.Manager
{
    public class SameSiteCookieManager : ICookieManager
    {
        private readonly ICookieManager _cookieManager;

        public SameSiteCookieManager() : this(new CookieManager())
        {
        }

        public SameSiteCookieManager(ICookieManager cookieManager)
        {
            _cookieManager = cookieManager;
        }

        public void AppendResponseCookie(IOwinContext context, string key, string value,
            CookieOptions options)
        {
            CheckSameSite(context, options);
            _cookieManager.AppendResponseCookie(context, key, value, options);
        }

        public void DeleteCookie(IOwinContext context, string key, CookieOptions options)
        {
            CheckSameSite(context, options);
            _cookieManager.DeleteCookie(context, key, options);
        }

        public string GetRequestCookie(IOwinContext context, string key)
        {
            return _cookieManager.GetRequestCookie(context, key);
        }

        private static void CheckSameSite(IOwinContext context, CookieOptions options)
        {
            if (options.SameSite != null || !CheckUserAgent(context))
            {
                return;
            }

            options.SameSite = SameSiteMode.None;
            options.Secure = true;
        }

        private static bool CheckUserAgent(IOwinContext context)
        {
            var userAgent = context.Request.Headers["User-Agent"];

            return !string.IsNullOrEmpty(userAgent) && userAgent.ToLower().Contains(Constants.UserAgents.ChromeUserAgent);
        }
    }
}