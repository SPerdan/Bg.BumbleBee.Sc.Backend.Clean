using Sitecore.Diagnostics;
using Sitecore.ExperienceForms;
using Sitecore.ExperienceForms.Mvc.Pipelines.RenderForm;
using Sitecore.Mvc.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web.Routing;

namespace BG.Foundation.Forms.Pipelines
{
    public class SetFormParameters : Sitecore.ExperienceForms.Mvc.Pipelines.RenderForm.SetFormParameters
    {
        private readonly IQueryStringProvider _queryStringProvider;

        public SetFormParameters(IQueryStringProvider queryStringProvider) : base(queryStringProvider)
        {
            _queryStringProvider = queryStringProvider;
        }

        public override void Process(RenderFormEventArgs args)
        {
            Assert.ArgumentNotNull(args, nameof(args));

            args.FormHtmlId = args.HtmlHelper.AttributeEncode(args.HtmlHelper.ViewData.TemplateInfo.GetFullHtmlFieldId(args.ViewModel.ItemId));

            args.Attributes = new Dictionary<string, object>
            {
                {Constants.SetParametersConstants.Enctype,Constants.SetParametersConstants.MultipartFormData},
                {Constants.SetParametersConstants.Id,args.FormHtmlId},
                {Constants.SetParametersConstants.DataScFxb,args.ViewModel.ItemId}
            };

            if (!string.IsNullOrEmpty(args.ViewModel.CssClass))
            {
                args.Attributes.Add(Constants.SetParametersConstants.CssClass, args.ViewModel.CssClass);
            }

            var dictionary = new Dictionary<string, object>();
            foreach (var key in _queryStringProvider.QueryParameters.AllKeys)
            {
                if (key == null)
                {
                    continue;
                }

                var values = _queryStringProvider.QueryParameters.GetValues(key);
                if (values != null && values.Any())
                {
                    dictionary[key] = string.Join(",", values);
                }
            }

            args.QueryString = new RouteValueDictionary(dictionary);
            args.RouteName = MvcSettings.SitecoreRouteName;
        }
    }
}