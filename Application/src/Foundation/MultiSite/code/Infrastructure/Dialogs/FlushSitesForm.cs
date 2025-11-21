using BG.Foundation.Multisite.Infrastructure.Events;
using BG.Foundation.Multisite.Infrastructure.Sites;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Eventing;
using Sitecore.Extensions;
using Sitecore.Globalization;
using Sitecore.Jobs;
using Sitecore.Publishing;
using Sitecore.Shell.Framework;
using Sitecore.Text;
using Sitecore.Web.UI.HtmlControls;
using Sitecore.Web.UI.Pages;
using Sitecore.Web.UI.Sheer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Constants = BG.Foundation.MultiSite.Constants;

namespace BG.Foundation.Multisite.Infrastructure.Dialogs
{
    public class FlushSitesForm : WizardForm
    {
        protected Border FlushTargets;
        protected Memo ErrorText;
        protected Literal Status;
        protected Memo ResultText;
        protected Checkbox RestartLocalServer;
        protected Checkbox RestartRemoteServer;

        private bool Cancelling => MainUtil.GetBool(Context.ClientPage.ServerProperties["__cancelling"], false);

        protected string JobHandle
        {
            get => StringUtil.GetString(this.ServerProperties[nameof(JobHandle)]);
            set
            {
                Assert.ArgumentNotNullOrEmpty(value, nameof(value));
                ServerProperties[nameof(JobHandle)] = value;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Context.ClientPage.IsEvent)
                return;
            BuildCheckList();
        }

        protected override void ActivePageChanged(string page, string oldPage)
        {
            base.ActivePageChanged(page, oldPage);
            switch (page)
            {
                case Constants.KeyWords.Settings:
                    return;
                case Constants.KeyWords.Flushing:
                    NextButton.Disabled = true;
                    BackButton.Disabled = true;
                    CancelButton.Disabled = true;
                    SheerResponse.SetInnerHtml(Constants.KeyWords.PublishingTarget, string.Empty);
                    SheerResponse.Timer(Constants.KeyWords.StartJob, 10);
                    break;
                default:
                {
                    if (page != Constants.KeyWords.LastPage)
                    {
                        return;
                    }

                    BackButton.Disabled = true;
                    break;
                }
            }
        }

        protected override void EndWizard()
        {
            if (!Cancelling && EventManager.Enabled)
            {
                Factory.GetDatabase(BumbleBeeScSettings.Constants.SitecoreTerms.Web).RemoteEvents.EventQueue.QueueEvent(new FlushRemoteEvent(RestartRemoteServer.Checked),true, false);
                Factory.GetDatabase(BumbleBeeScSettings.Constants.SitecoreTerms.Master).RemoteEvents.EventQueue.QueueEvent(new FlushRemoteEvent(RestartLocalServer.Checked), false, true);
            }
            Windows.Close();
        }

        private void BuildCheckList()
        {
            FlushTargets.Controls.Clear();
            var str2 = Settings.DefaultPublishingTargets.ToLowerInvariant();
            var str = new ListString(Registry.GetString(Constants.Items.PublishTarget));
            PublishManager.GetPublishingTargets(Context.ContentDatabase).ForEach(target =>
            {
                var str1 = "pb_" + ShortID.Encode(target.ID);
                var htmlGenericControl1 = new HtmlGenericControl(Constants.KeyWords.Input);
                FlushTargets.Controls.Add(htmlGenericControl1);
                htmlGenericControl1.Attributes[Constants.KeyWords.Type] = Constants.KeyWords.Checkbox;
                htmlGenericControl1.ID = str1;
                var flag = str2.IndexOf("|" + target.Key + "|", StringComparison.InvariantCulture) >= 0 || str.Contains(target.ID.ToString());
                if (flag)
                {
                    htmlGenericControl1.Attributes[Constants.KeyWords.Checked] = Constants.KeyWords.Checked;
                }

                htmlGenericControl1.Disabled = !target.Access.CanWrite();
                var htmlGenericControl2 = new HtmlGenericControl(Constants.KeyWords.Label);
                FlushTargets.Controls.Add(htmlGenericControl2);
                htmlGenericControl2.Attributes[Constants.KeyWords.For] = str1;
                htmlGenericControl2.InnerText = target.DisplayName;
                FlushTargets.Controls.Add(new LiteralControl("<br>"));
            });
        }

        protected void CheckStatus()
        {
            var handle = Handle.Parse(JobHandle);
            if (!handle.IsLocal)
            {
                SheerResponse.Timer(nameof(CheckStatus), Settings.Publishing.PublishDialogPollingInterval);
            }
            else
            {
                var status = PublishManager.GetStatus(handle);
                
                if (status == null)
                {
                    var exception = new Exception("The flushing process was unexpectedly interrupted.");
                    throw exception;
                }

                ProcessStatus(status);
            }
        }

        private void ProcessStatus(PublishStatus status)
        {
            if (status.Failed)
            {
                ProcessForm(status, "Could not process. Please Try again");
            }

            if (status.IsDone)
            {
                ProcessForm(status, "Items processed: {0}.", "Job ended: Initialize Sites Refresh.");
            }
            else
            {
                string message;

                if (status.State == JobState.Running)
                {
                    message = Translate.Text("Database:") + " " + StringUtil.Capitalize(status.CurrentTarget.NullOr(db => db.Name)) + "<br/><br/>" + Translate.Text("Language:") + " " + status.CurrentLanguage.NullOr(lang => lang.CultureInfo.DisplayName) + "<br/><br/>" + Translate.Text("Processed:") + " " + status.Processed;
                }
                else
                {
                    message = status.State != JobState.Initializing ? Translate.Text("Queued.") : Translate.Text("Initializing.");
                }

                SheerResponse.SetInnerHtml(Constants.KeyWords.PublishingTarget, message);
                SheerResponse.Timer(nameof(CheckStatus), Settings.Publishing.PublishDialogPollingInterval);
            }
        }

        private void ProcessForm(PublishStatus status, string statusMessage, string resultsMessage = null)
        {
            Status.Text = Translate.Text(statusMessage, status.Processed.ToString());
            Active = Constants.KeyWords.LastPage;
            BackButton.Disabled = true;
            var resultText = StringUtil.StringCollectionToString(status.Messages, "\n");
            
            if (!string.IsNullOrEmpty(resultText))
            {
                ResultText.Value = string.IsNullOrEmpty(resultsMessage) ? resultText : $"{resultText}{Environment.NewLine}{Translate.Text(resultsMessage)}";
            }
        }

        protected void StartJob()
        {
            var publishingTargetDatabases = GetPublishingTargetDatabases();
            if (publishingTargetDatabases.Any())
            {
                var handle = MultiSitesManager.PublishSites(publishingTargetDatabases);
                if (handle != null)
                {
                    JobHandle = handle.ToString();
                    SheerResponse.Timer(Constants.KeyWords.CheckStatus, 400);
                }
                else
                {
                    Active = Constants.KeyWords.LastPage;
                    BackButton.Disabled = true;
                    ResultText.Value = Status.Text = Translate.Text("Oops looks like something went wrong. Please try again or have a developer check the logs.");
                }
            }
            else
            {
                MultiSitesManager.Flush();
                Active = Constants.KeyWords.LastPage;
                BackButton.Disabled = true;
                ResultText.Value = Status.Text = Translate.Text(Constants.KeyWords.Flushed);
            }
        }

        private static List<Database> GetPublishingTargetDatabases()
        {
            var databaseList = new List<Database>();
            foreach (var publishingTarget in GetPublishingTargets())
            {
                var name = publishingTarget[Constants.KeyWords.TargetDatabase];
                var database = Factory.GetDatabase(name);
                Assert.IsNotNull((object)database, typeof(Database), Translate.Text("Database \"{0}\" not found."), (object)name);
                databaseList.Add(database);
            }
            return databaseList;
        }

        private static IEnumerable<Item> GetPublishingTargets()
        {
            var objList = new List<Item>();
            foreach (string key in Context.ClientPage.ClientRequest.Form.Keys)
            {
                if (key == null || !key.StartsWith("pb_", StringComparison.InvariantCulture)) 
                    continue;

                var obj = Context.ContentDatabase.Items[ShortID.Decode(key.Substring(3))];
                Assert.IsNotNull(obj, typeof(Item), "Publishing target not found.");
                objList.Add(obj);
            }
            return objList;
        }
    }
}