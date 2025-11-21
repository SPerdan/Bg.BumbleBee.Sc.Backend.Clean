using BG.Foundation.Forms.Models;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Processing;
using Sitecore.ExperienceForms.Processing.Actions;
using BG.Foundation.Forms.Utils;

namespace BG.Foundation.Forms.FormCustomAction
{
    public class SendMailAction : SubmitActionBase<SendMailActionData>
    {
        public SendMailAction(ISubmitActionData submitActionData) : base(submitActionData)
        {
        }

        /// <summary>
        /// Main Execute method responsible for triggering the e-mail submission
        /// </summary>
        /// <param name="data"></param>
        /// <param name="formSubmitContext"></param>
        /// <returns></returns>
        protected override bool Execute(SendMailActionData data, FormSubmitContext formSubmitContext)
        {
            Assert.ArgumentNotNull(formSubmitContext, nameof(formSubmitContext));
            return new EmailUtil().SendEmail(data, formSubmitContext);
        }
    }
}