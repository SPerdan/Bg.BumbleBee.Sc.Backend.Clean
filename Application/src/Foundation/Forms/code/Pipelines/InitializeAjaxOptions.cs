using Sitecore.ExperienceForms.Mvc;
using Sitecore.ExperienceForms.Mvc.Pipelines.RenderForm;

namespace BG.Foundation.Forms.Pipelines
{
    public class InitializeAjaxOptions : Sitecore.ExperienceForms.Mvc.Pipelines.RenderForm.InitializeAjaxOptions
    {
        public InitializeAjaxOptions(IFormRenderingContext formRenderingContext)
            : base(formRenderingContext)
        {
        }

        public override void Process(RenderFormEventArgs args)
        {
            if (!args.IsPost && !args.QueryString.ContainsKey(Constants.SetParametersConstants.ContextItem))
            {
                var item = Sitecore.Context.Item;
                if (item != null)
                {
                    args.QueryString.Add(Constants.SetParametersConstants.ContextItem, item.ID.ToShortID().ToString());
                }
            }

            base.Process(args);
        }
    }
}