using BG.Foundation.Forms.Models;
using BG.Foundation.Forms.Utils;
using Newtonsoft.Json.Linq;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Mvc.Pipelines.ExecuteSubmit;
using Sitecore.Mvc.Pipelines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

namespace BG.Foundation.Forms.Pipelines
{
    public class SpamCheckFormSubmission : MvcPipelineProcessor<ExecuteSubmitActionsEventArgs>
    {
        public SpamCheckFormSubmission()
        {
        }

        public override void Process(ExecuteSubmitActionsEventArgs args)
        {
            if (args == null)
            {
                return;
            }

            try
            {
                var formItem = Context.Database.GetItem(new ID(args.FormSubmitContext.FormId));

                if (formItem == null)
                {
                    return;
                }

                var emailUtil = new EmailUtil();

                if (emailUtil.PerformSpamCheck(formItem))
                {
                    emailUtil.GetSpamControlEntities();

                    // Get submitted form content
                    var fieldData = args.FormSubmitContext.Fields
                                                                .Where(ff => emailUtil.IsFieldControlled(emailUtil.ControlledFormFieldTypes, ff))
                                                                .Select(ff => ((InputViewModel<string>)ff).Value);
                    var combinedTextData = String.Join(" ", fieldData);

                    if (
                            !String.IsNullOrEmpty(combinedTextData)
                            && emailUtil.IsSpam(combinedTextData, emailUtil.RestrictedWords, emailUtil.AllowDomains)
                            && ProcessFormActions(args, emailUtil, formItem)
                        )
                    {
                        var referrer = Context.HttpContext.Request.UrlReferrer.ToString();
                        Log.Info("[SpamCheckFormSubmission] - Blocked Form Submission: " + formItem.Name + " " + formItem.ID + " - ULR: " + referrer, this);
                        args.AbortPipeline();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }
        }

        private bool ProcessFormActions(ExecuteSubmitActionsEventArgs args, EmailUtil emailUtil, Item formItem)
        {
            var abortPipeline = false;
            var actionsList = new List<Item>();

            var submitActionDefinitions = formItem.Axes.GetDescendants()
                                                                            .Where(x => x.TemplateID
                                                                                                    .ToString()
                                                                                                    .Equals(Constants.SubmitActionDefinitions.SubmitActionDefinition)
                                                                            );

            foreach (var action in submitActionDefinitions)
            {
                var actionId = action.Fields[Constants.SubmitActionDefinitions.SubmitActionName]?.Value;

                if (!string.IsNullOrEmpty(actionId) && ID.IsID(actionId))
                {
                    if (emailUtil.ControlledSubmitC360Actions.FirstOrDefault(x => x.ID.ToString() == actionId) != null)
                    {
                        actionsList.Add(action);
                        abortPipeline = true;
                    }

                    if (emailUtil.ControlledSubmitEmailActions.FirstOrDefault(x => x.ID.ToString() == actionId) != null)
                    {
                        actionsList.Add(action);
                        abortPipeline = true;
                    }
                }
            }

            if (abortPipeline)
            {
                ProcessEmails(args, formItem, emailUtil, actionsList);
            }

            return abortPipeline;
        }

        private void ProcessEmails(ExecuteSubmitActionsEventArgs args, Item formItem, EmailUtil emailUtil, List<Item> actionsList)
        {
            var emailTemplateId = string.Empty;
            Item emailTemplateItem = null;
            MailMessage emailMessage = null;

            emailUtil.SpamEmail = formItem[Templates.FormSpamControl.SpamFields.SpamEmailFieldID];
            emailUtil.SpamSubject = formItem[Templates.FormSpamControl.SpamFields.SpamSubjectFieldID];

            // Extract any email template ID from the action parameters
            foreach (var actionItem in actionsList)
            {
                string parameters = actionItem.Fields[Constants.SubmitActionDefinitions.Parameters]?.ToString();

                if (!string.IsNullOrEmpty(parameters))
                {
                    // Parse the parameters JSON to find the email template ID
                    JObject actionParameters = JObject.Parse(parameters);
                    emailTemplateId = actionParameters[Constants.SubmitActionDefinitions.ReferenceId]?.ToString();

                    if (!string.IsNullOrEmpty(emailTemplateId) && ID.IsID(emailTemplateId))
                    {
                        emailTemplateItem = Context.Database.GetItem(new ID(emailTemplateId));
                        break;
                    }
                }
            }

            if (emailTemplateItem != null)
            {
                var emailTemplate = new EmailMessage(emailTemplateItem);
                emailUtil.SetEmailForSpam(emailTemplate);
                emailMessage = emailUtil.BuildEmail(emailTemplate, args.FormSubmitContext);
            }
            else
            {
                var referrer = Context.HttpContext.Request.UrlReferrer.ToString();
                emailMessage = emailUtil.BuildRawEmail(args.FormSubmitContext, formItem, referrer);
            }

            if (emailMessage != null)
            {
                MainUtil.SendMail(emailMessage);
            }
        }
    }
}