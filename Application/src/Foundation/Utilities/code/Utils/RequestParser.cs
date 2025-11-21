using Sitecore.Diagnostics;
using System;
using System.Web;

namespace BG.Foundation.Utilities.Utils
{
    public class RequestParser : IRequestParser
    {
        public string GetIp()
        {
            string ip;
            try
            {
                ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

                return string.IsNullOrWhiteSpace(ip)
                    ? HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]
                    : ip.Split(',')[0]?.Split(':')[0];
            }
            catch (Exception ex)
            {
                Log.SingleError(ex.Message, ex);
            }
            return null;
        }
    }
}