using BG.Foundation.EntityFramework.Repositories;
using Sitecore.Diagnostics;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web;
using System.Web.Mvc;

namespace BG.Project.BGWebsite
{
    [ExcludeFromCodeCoverage]
    public class Global : Sitecore.Web.Application
    {
        public override void Application_Start(object sender, EventArgs args)
        {
            base.Application_Start(sender, args);
            UserProfileContext db = new UserProfileContext();
            db.Database.Initialize(true);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var exception = Server.GetLastError();
            var url = HttpContext.Current.Request.RawUrl;
            if (exception is HttpAntiForgeryException && !string.IsNullOrEmpty(url) &&  url.Contains(Constants.ApiPaths.FormBuilder))
            {
                Response.Clear();
                Server.ClearError();
                Response.Redirect("/SessionExpired", true);
                return;
            }
            Log.Error(exception.Message, exception, this);

            if (Request.Url.PathAndQuery == "/500") return;

            Response.Clear();
            if (!(exception is HttpException)) return;

            Server.ClearError();

            Response.Redirect("/500");
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            Context.Items["IIS_WasUrlRewritten"] = false;
        }
    }
}