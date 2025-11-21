using Sitecore.Configuration;
using Sitecore.Resources.Media;
using System.Web;
using BG.Feature.Dianoga;
using BG.Feature.Dianoga.Utility;

namespace BG.Project.BGWebsite.Pipelines
{
    public class MediaRequestHandlerError : MediaRequestHandler
    {
        protected override bool DoProcessRequest(HttpContext context)
        {
            var request = MediaManager.ParseMediaRequest(context.Request);

            if (request == null)
            {
                return false;
            }

            var media = MediaManager.GetMedia(request.MediaUri);

            if (media != null)
            {
                return ProcessBaseRequest(context, request, media);
            }

            string notFoundUrl = Settings.ItemNotFoundUrl;


            if (Settings.RequestErrors.UseServerSideRedirect)
            {
                HttpContext.Current.Server.TransferRequest(notFoundUrl);
            }
            else
            {
                HttpContext.Current.Response.Redirect(notFoundUrl);
            }

            return true;
        }

        public bool ProcessBaseRequest(HttpContext context, MediaRequest request, Media media)
        {
            request.AddCustomOptions(context);
            return DoProcessRequest(context, request, media);
        }
    }
}