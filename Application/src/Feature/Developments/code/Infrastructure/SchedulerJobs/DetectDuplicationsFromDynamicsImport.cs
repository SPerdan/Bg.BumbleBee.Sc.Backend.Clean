using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Utilities.Extensions;
using BG.Foundation.Utilities.Utils;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Tasks;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;
using System.Web.Mvc;

namespace BG.Feature.Developments.Infrastructure.SchedulerJobs
{
    public class DetectDuplicationsFromDynamicsImport
    {
        private IDateTimeWrapper _dateTimeWrapper;
        private IDataTableToHTML _dataTableToHTML;

        public void Execute(Item[] items, CommandItem commandItem, ScheduleItem scheduleItem)
        {
            // Run against Master only
            if (commandItem.Database.Name != Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Master)
            {
                return;
            }

            _dateTimeWrapper = DependencyResolver.Current.GetService<IDateTimeWrapper>();

            var timeFrameStart = DatetimeHelper.ParseTimeFrame(commandItem.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameStart]);
            var timeFrameEnd = DatetimeHelper.ParseTimeFrame(commandItem.InnerItem[Foundation.BumbleBeeScSettings.Templates.SpecificTimeFrameTaskCommand.Fields.TimeFrameEnd]);

            if (timeFrameStart == null || timeFrameEnd == null || !DatetimeHelper.SchedulerIsDue(scheduleItem, timeFrameStart.Value, timeFrameEnd.Value, _dateTimeWrapper.GetCurrentDateTime()))
            {
                return;
            }

            Context.Database = commandItem.Database;

            DataTable[] emailContentData = BuildDataInfo();

            if (emailContentData[0].Rows.Count > 0 || emailContentData[1].Rows.Count > 0 || emailContentData[2].Rows.Count > 0)
            {
                try
                {
                    MailMessage emailMessage = GetFeedbackEmailData(emailContentData, commandItem);
                    MainUtil.SendMail(emailMessage);
                }
                catch (Exception e)
                {
                    Log.Error("Detect Duplications From Dynamics Import Task - Error sending e-mail", e, this);
                }
            }
            else
            {
                Log.Info("Detect Duplications From Dynamics Import Task Ran - No duplications found.", this);
            }

            return;
        }

        public virtual DataTable[] BuildDataInfo()
        {
            // SQL Item IDs
            var devFieldID = Templates.DynamicsData.Development.Fields.DevelopmentID.Guid;
            var devTemplateID = Templates.DynamicsData.Development.ID.Guid;

            var phaseFieldID = Templates.DynamicsData.Property.Fields.PhaseID.Guid;
            var phaseTemplateID = Templates.DynamicsData.Phase.ID.Guid;

            var propertyFieldID = Templates.DynamicsData.Property.Fields.PropertyID.Guid;
            var propertyTemplateID = Templates.DynamicsData.Property.ID.Guid;

            return new DataTable[]
            {
                    RunDBCheck(devFieldID, devTemplateID),
                    RunDBCheck(phaseFieldID, phaseTemplateID),
                    CheckPropertyPublished(RunDBCheck(propertyFieldID, propertyTemplateID))
            };
        }

        public virtual DataTable RunDBCheck(Guid fieldID, Guid templateID)
        {
            var connectionTimeoutStr = Sitecore.Configuration.Settings.GetSetting(Constants.SQLTimeoutValues.ConnectionTimeout).Trim();
            var commandTimeoutStr = Sitecore.Configuration.Settings.GetSetting(Constants.SQLTimeoutValues.CommandTimeout).Trim();

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings[Sitecore.Context.Database.ConnectionStringName].ConnectionString);
            if (!string.IsNullOrWhiteSpace(connectionTimeoutStr))
            {
                Int32 connectTimeoutInt;
                if (Int32.TryParse(connectionTimeoutStr, out connectTimeoutInt))
                {
                    builder.ConnectTimeout = connectTimeoutInt;
                }
            }

            using (var sqlCon = new SqlConnection(builder.ConnectionString))
            {
                var dt = new DataTable();
                var sql_cmnd = new SqlCommand("GET_DUPLICATES", sqlCon);
                sql_cmnd.CommandType = CommandType.StoredProcedure;
                sql_cmnd.Parameters.AddWithValue("@fieldId", fieldID);
                sql_cmnd.Parameters.AddWithValue("@templateId", templateID);
                if (!string.IsNullOrWhiteSpace(commandTimeoutStr))
                {
                    Int32 commandTimeoutInt;
                    if (Int32.TryParse(commandTimeoutStr, out commandTimeoutInt))
                    {
                        builder.ConnectTimeout = commandTimeoutInt;
                    }
                }

                try
                {
                    sqlCon.Open();
                    dt.Load(sql_cmnd.ExecuteReader());
                    sqlCon.Close();
                    return dt;
                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message, ex, sqlCon);
                    return new DataTable();
                }
            }
        }

        public virtual MailMessage GetFeedbackEmailData(DataTable[] emailContentsData, CommandItem commandItem)
        {
            var commandItemEmailMessageItems = ItemExtensions.GetItemById(commandItem.ID);

            var emailFromAddress = commandItemEmailMessageItems.Fields[BG.Foundation.Forms.Templates.EmailTemplate.FromFieldID].Value;
            var emailToAddress = commandItemEmailMessageItems.Fields[BG.Foundation.Forms.Templates.EmailTemplate.ToFieldID].Value;
            var emailBCCAddress = commandItemEmailMessageItems.Fields[BG.Foundation.Forms.Templates.EmailTemplate.BCCFieldID].Value;
            var emailSubjectLine = commandItemEmailMessageItems.Fields[BG.Foundation.Forms.Templates.EmailTemplate.SubjectFieldID].Value;
            var emailBodyRichText = commandItemEmailMessageItems.Fields[BG.Foundation.Forms.Templates.EmailTemplate.BodyRichTextFieldID].Value;

            _dataTableToHTML = DependencyResolver.Current.GetService<IDataTableToHTML>();
            var emailBodyHTML = new StringBuilder(emailBodyRichText);

            emailBodyHTML.Replace(Constants.DynamicsDuplicationsSystemTask.TaskRunDate, DateTime.Now.ToString(Constants.DynamicsDuplicationsSystemTask.TaskRunFormatDate));

            emailBodyHTML.Replace(
                Constants.DynamicsDuplicationsSystemTask.EmailTokenDevsTable,
                emailContentsData[0].Rows.Count > 0 ? _dataTableToHTML.Convert(emailContentsData[0],
                    Constants.DynamicsDuplicationsSystemTask.TableAttribute,
                    null,
                    Constants.DynamicsDuplicationsSystemTask.TableThAttribute,
                    Constants.DynamicsDuplicationsSystemTask.TableTdAttribute)
                : Constants.DynamicsDuplicationsSystemTask.NoEmailDataAvailable);

            emailBodyHTML.Replace(
                Constants.DynamicsDuplicationsSystemTask.EmailTokenPhasesTable,
                emailContentsData[1].Rows.Count > 0 ? _dataTableToHTML.Convert(emailContentsData[1],
                    Constants.DynamicsDuplicationsSystemTask.TableAttribute,
                    null,
                    Constants.DynamicsDuplicationsSystemTask.TableThAttribute,
                    Constants.DynamicsDuplicationsSystemTask.TableTdAttribute)
                : Constants.DynamicsDuplicationsSystemTask.NoEmailDataAvailable);

            emailBodyHTML.Replace(
                Constants.DynamicsDuplicationsSystemTask.EmailTokenPropsTable,
                emailContentsData[2].Rows.Count > 0 ? _dataTableToHTML.Convert(emailContentsData[2],
                    Constants.DynamicsDuplicationsSystemTask.TableAttribute,
                    null,
                    Constants.DynamicsDuplicationsSystemTask.TableThAttribute,
                    Constants.DynamicsDuplicationsSystemTask.TableTdAttribute)
                : Constants.DynamicsDuplicationsSystemTask.NoEmailDataAvailable);

            return BuildEmailObject(emailFromAddress, emailToAddress, emailSubjectLine, emailBCCAddress, emailBodyHTML);
        }

        public virtual MailMessage BuildEmailObject(string emailFromAddress, string emailToAddress, string emailSubjectLine, string emailBCCAddress, StringBuilder emailBodyHTML)
        {
            if (string.IsNullOrWhiteSpace(emailFromAddress))
            {
                throw new ArgumentNullException(nameof(emailFromAddress), "emailFromAddress is empty or null");
            }
            if (string.IsNullOrWhiteSpace(emailToAddress))
            {
                throw new ArgumentNullException(nameof(emailToAddress), "emailToAddress is empty or null");
            }
            if (string.IsNullOrWhiteSpace(emailSubjectLine))
            {
                throw new ArgumentNullException(nameof(emailSubjectLine), "emailSubjectLine is empty or null");
            }
            if (string.IsNullOrWhiteSpace(emailBodyHTML.ToString()))
            {
                throw new ArgumentNullException(nameof(emailBodyHTML), "emailBodyHTML is empty or null");
            }

            var emailMessage = new MailMessage();
            emailMessage.From = new MailAddress(emailFromAddress);
            emailMessage.To.Add(new MailAddress(emailToAddress));
            emailMessage.Subject = emailSubjectLine;
            emailMessage.Body = emailBodyHTML.ToString();

            if (!string.IsNullOrWhiteSpace(emailBCCAddress))
            {
                emailMessage.Bcc.Add(new MailAddress(emailBCCAddress));
            }

            emailMessage.IsBodyHtml = true;

            return emailMessage;
        }

        public virtual DataTable CheckPropertyPublished(DataTable dataTableData)
        {
            if (dataTableData.Rows.Count > 0)
            {
                dataTableData.Columns.Add(Constants.DynamicsDuplicationsSystemTask.DataTableNewColumnPropertyPublished, typeof(System.Boolean));
                foreach (DataRow row in dataTableData.Rows)
                {
                    row[Constants.DynamicsDuplicationsSystemTask.DataTableNewColumnPropertyPublished] = IsPropertyPublished(row["ItemId"].ToString()) ? true : false;
                }
            }

            return dataTableData;
        }

        public virtual bool IsPropertyPublished(string PropertyID)
        {
            if (string.IsNullOrWhiteSpace(PropertyID))
            {
                throw new ArgumentNullException(nameof(PropertyID), "PropertyID is empty or null");
            }

            var PropertySitecoreID = new ID(PropertyID);
            string PropertyReleasedValue;
            bool PropertyReleased;

            ItemExtensions.TryGetFieldValue(ItemExtensions.GetItemById(PropertySitecoreID), Templates.DynamicsData.Property.Fields.ReleaseToInternet, out PropertyReleasedValue);
            Boolean.TryParse(PropertyReleasedValue, out PropertyReleased);

            return PropertyReleased;
        }

    }
}