using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.MailNotification;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Utilities.Extensions;
using BG.Foundation.MailNotifications.Helpers;
using HtmlAgilityPack;
using Sitecore.Data.Items;
using Sitecore.Links;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BG.Feature.Developments.Services
{
    public class SendNotificationEmailService : ISendNotificationEmailService
    {
        private readonly IDevelopmentsNotificationsService _notificationService;
        private readonly IDevelopmentsService _developmentsService;

        public SendNotificationEmailService(IDevelopmentsNotificationsService notificationService, IDevelopmentsService developmentsService)
        {
            _notificationService = notificationService;
            _developmentsService = developmentsService;
        }

        public void SendNotificationEmail(bool api = false)
        {
            var searchUrlItem = ItemExtensions.GetReferencedItem(
                Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage,
                Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);
            var searchUrl = LinkManager.GetItemUrl(searchUrlItem).BuildUrl();

            var emailTemplate = _notificationService.GetNotificationEmailMessageData(Sitecore.Context.Database);
            var defaultTemplate = emailTemplate.BodyRichText;

            var alerts = _notificationService.GetMailNotificationModels();
            var emailLoggingControlModel = SendMailHelper.GetEmailLoggingControlModel();
            var searchLocations = new List<string>();
            bool sent;

            foreach (var alert in alerts)
            {
                if (alert.Items == null || !alert.Items.Any())
                {
                    if (!api)
                    {
                        // update last sent email date
                        _notificationService.UpdateDateSendNotification(alert.SearchId, DateTime.UtcNow);
                    }

                    continue;
                }

                var marketingTrackingUrl = _developmentsService.GetMarketingTrackingData(Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.SavedSearchResultsEmail)
                                                                            .Replace(
                                                                                Constants.EmailNotification.Tokens.MarketingEmailSubjectLine,
                                                                                Uri.EscapeDataString(emailTemplate.Subject)
                                                                            );

                var contentToSend = BuildNotificationBody(defaultTemplate, alert, searchUrl, marketingTrackingUrl);

                string emailAddress;
                bool log;

                if (api)
                {
                    emailAddress = emailLoggingControlModel.EmailAddress;
                    log = true;
                }
                else
                {
                    emailAddress = alert.Email;
                    log = emailLoggingControlModel.Log;
                }

                emailTemplate.To = emailAddress;
                emailTemplate.BodyRichText = contentToSend;
                sent = false;

                if (api)
                {
                    Foundation.Common.Helpers.DeveloperLogHelper.Log($"Notification Email : Alert email address : {alert.Email} - Alert Id : {alert.SearchId} - Search Location : {alert.SearchLocation}");
                    if (!searchLocations.Contains(alert.SearchLocation))
                    {
                        searchLocations.Add(alert.SearchLocation);
                    }
                    else
                    {
                        continue;
                    }
                }

                sent = _notificationService.SendNotificationEmail(emailTemplate, true, addHeader: true, log: log);

                // update last sent email date
                if (sent && !api)
                {
                    _notificationService.UpdateDateSendNotification(alert.SearchId, DateTime.UtcNow);
                }
            }
        }

        private string BuildNotificationBody(string body, MailNotificationModel notification, string searchUrl, string subjectLine)
        {
            var newBody = BuildBodyWithStaticTokens(body, notification, searchUrl, subjectLine);

            var bodyWithDynamicBody = BuildBodyWithDynamicTokens(newBody, notification, subjectLine);

            return bodyWithDynamicBody;
        }

        private string BuildBodyWithStaticTokens(string body, MailNotificationModel notification, string searchUrl, string marketingTrackingUrl)
        {
            var fullResultsUrl = _notificationService.GetFullResultsUrl(searchUrl, notification.SearchLocation,
                notification.SearchBedrooms, notification.SearchPropertyType, notification.SearchPrice, notification.SearchLatitude, notification.SearchLongitude,
                notification.SearchBoundaryEntityType);

            marketingTrackingUrl = '?' + marketingTrackingUrl;

            var replacements = new Dictionary<string, string>
            {
                {Constants.EmailNotification.Tokens.DevelopmentsCount, notification.Items.Count().ToString()},
                {
                    Constants.EmailNotification.Tokens.PropertiesCount,
                    notification.Items.Where(x => x.Properties != null).SelectMany(x => x.Properties).Count().ToString()
                },
                {Constants.EmailNotification.Tokens.SearchText, notification.SearchLocation},
                {Constants.EmailNotification.Tokens.FullResultsLink, fullResultsUrl},
                {Constants.EmailNotification.Tokens.MarketingTrackingTokenStatic, marketingTrackingUrl}
            };

            return body.ReplaceKeywords(replacements);
        }

        private string BuildBodyWithDynamicTokens(string body, MailNotificationModel notification, string marketingTrackingUrl)
        {
            if (notification.Items == null || !notification.Items.Any())
            {
                return body;
            }

            var dynamicReplacements = new Dictionary<string, string>();
            var devItems = notification.Items.ToList();
            var rowNr = devItems.Count / Constants.EmailNotification.MaxDevelopmentsOnARow + devItems.Count % Constants.EmailNotification.MaxDevelopmentsOnARow;

            var document = new HtmlDocument();
            document.LoadHtml(body);

            // get templates of default development column and properties rows
            var defColContent = GetTemplateDevContent(document);
            var evenRowContent = GetTemplatePropContent(document, true);
            var oddRowContent = GetTemplatePropContent(document, false);

            // added necessary html rows
            document = AppendDevelopmentsRowsHtmlContent(document, rowNr);

            // generate dynamic tokens foreach development
            foreach (var dev in devItems)
            {
                var devIndex = devItems.IndexOf(dev);
                var rowIndex = devIndex / Constants.EmailNotification.MaxDevelopmentsOnARow;

                document = AddDevelopmentColumnHtmlContent(document, defColContent, rowIndex, devIndex);

                // for developments each token will be appended with an identifier (rowIndex + devIndex)
                var devTokenIdentifier = $"{rowIndex}{devIndex}";

                GenerateDevTokens(dynamicReplacements, devTokenIdentifier, dev.DevelopmentPage);

                // cleanup prop rows
                // if no properties remove the properties template
                var propIndex = 0;
                if (dev.Properties == null || !dev.Properties.Any())
                {
                    document = CleanupPropRows(document, rowIndex, devIndex % Constants.EmailNotification.MaxDevelopmentsOnARow, devIndex, propIndex);
                    continue;
                }

                // if one property remove the second property row from template
                if (dev.Properties.Count() == 1)
                {
                    GeneratePropTokens(dynamicReplacements, dev.Properties.ToList()[propIndex], dev.DevelopmentPage, $"{rowIndex}{devIndex}{propIndex}");

                    document = CleanupPropRows(document, rowIndex, devIndex % Constants.EmailNotification.MaxDevelopmentsOnARow, devIndex, propIndex, true);
                    continue;
                }

                // add necessary properties rows
                foreach (var prop in dev.Properties)
                {
                    propIndex = dev.Properties.ToList().IndexOf(prop);
                    // for properties each token will be appended with an identifier (rowIndex + devIndex + propIndex)
                    var propTokenIdentifier = $"{rowIndex}{devIndex}{propIndex}";

                    GeneratePropTokens(dynamicReplacements, prop, dev.DevelopmentPage, propTokenIdentifier);

                    document = AddPropertyRowHtmlContent(document, oddRowContent, evenRowContent, rowIndex, devIndex % Constants.EmailNotification.MaxDevelopmentsOnARow, devIndex, propIndex);
                }
            }

            marketingTrackingUrl = '&' + marketingTrackingUrl;

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.MarketingTrackingTokenDynamic,
                marketingTrackingUrl
            );

            var replacedHtml = document.DocumentNode.OuterHtml.ReplaceKeywords(dynamicReplacements);

            return replacedHtml;
        }

        private static string GetTemplateDevContent(HtmlDocument document)
        {
            var devCols = GetDevelopmentColumns(document, 0);

            return devCols[0]?.InnerHtml;
        }

        private static string GetTemplatePropContent(HtmlDocument document, bool isEven)
        {
            var devCols = GetDevelopmentColumns(document, 0);
            var propRows = devCols?[0].SelectNodes(".//tr[@class='" + Constants.EmailNotification.PropRowClass + "']");

            if (propRows == null || propRows.Count != Constants.EmailNotification.DefaultPropertiesNrInTheTemplate)
            {
                return string.Empty;
            }

            return isEven ? propRows.First().InnerHtml : propRows.Last().InnerHtml;
        }

        private static HtmlDocument AppendDevelopmentsRowsHtmlContent(HtmlDocument document, int rowNr)
        {
            var devContainer = document.DocumentNode.SelectSingleNode("//table[@id='" + Constants.EmailNotification.DevMainContainerId + "']");
            if (devContainer == null)
            {
                return document;
            }

            var devRow = devContainer.SelectSingleNode(".//tr[@class='" + Constants.EmailNotification.DevRowClass + "']");
            if (devRow == null)
            {
                return document;
            }

            for (var i = 0; i < rowNr - 1; i++)
            {
                var newRow = devRow.CloneNode(true);
                devRow.ParentNode.InsertAfter(newRow, devRow);
            }

            return document;
        }

        private static HtmlDocument AddDevelopmentColumnHtmlContent(HtmlDocument document, string defCol, int rowIndex, int devIndex)
        {
            var devCols = GetDevelopmentColumns(document, rowIndex);
            if (devCols == null || devCols.Count != Constants.EmailNotification.MaxDevelopmentsOnARow)
            {
                return document;
            }

            // add dev column if odd index
            if (devIndex % Constants.EmailNotification.MaxDevelopmentsOnARow > 0)
            {
                var devCol = devCols.Last();
                devCol.InnerHtml = ReplaceDefaultDevTokens(defCol, $"{rowIndex}{devIndex}");
            }
            else
            {
                var devRefCol = devCols.First();
                devRefCol.InnerHtml = ReplaceDefaultDevTokens(defCol, $"{rowIndex}{devIndex}");
            }

            return document;
        }

        private static HtmlDocument CleanupPropRows(HtmlDocument document, int rowIndex, int colIndex, int devIndex, int propIndex, bool isSingleRow = false)
        {
            var devCols = GetDevelopmentColumns(document, rowIndex);
            if (devCols == null)
            {
                return document;
            }

            var devCol = devCols[colIndex];
            var defaultPropRows = devCol.SelectNodes(".//tr[@class='" + Constants.EmailNotification.PropRowClass + "']");
            if (defaultPropRows == null || defaultPropRows.Count != Constants.EmailNotification.DefaultPropertiesNrInTheTemplate)
            {
                return document;
            }

            if (!isSingleRow)
            {
                // delete properties header
                defaultPropRows.First().SelectNodes("./preceding-sibling::tr").Last().Remove();
                // delete rows
                foreach (var row in defaultPropRows)
                {
                    row.Remove();
                }
            }
            else
            {
                // replace tokens for the single row
                var devRefCol = defaultPropRows.First();
                devRefCol.InnerHtml = ReplaceDefaultPropTokens(devRefCol.InnerHtml, $"{rowIndex}{devIndex}{propIndex}");
                defaultPropRows.Last().Remove();
            }

            return document;
        }

        private static HtmlDocument AddPropertyRowHtmlContent(HtmlDocument document, string oddNodeContent, string evenNodeContent, int rowIndex, int colIndex, int devIndex, int propIndex)
        {
            var devCols = GetDevelopmentColumns(document, rowIndex);
            if (devCols == null)
            {
                return document;
            }

            var devCol = devCols[colIndex];
            if (devCol == null)
            {
                return document;
            }

            var defaultPropRows = devCol.SelectNodes(".//tr[@class='" + Constants.EmailNotification.PropRowClass + "']");
            if (defaultPropRows == null || defaultPropRows.Count < Constants.EmailNotification.DefaultPropertiesNrInTheTemplate)
            {
                return document;
            }

            if (propIndex == 0 || propIndex == 1)
            {
                // no need to append in template, we have already the content from the default template
                var devRefRow = defaultPropRows[propIndex];
                devRefRow.InnerHtml = ReplaceDefaultPropTokens(devRefRow.InnerHtml,
                    $"{rowIndex}{devIndex}{propIndex}");
            }
            else
            {
                // append property row content after last row and replace tokens
                var lastPropRowAdded = devCol.SelectNodes(".//tr[@class='" + Constants.EmailNotification.PropRowClass + "']").Last();
                var newNode = lastPropRowAdded.Clone();
                newNode.InnerHtml = propIndex % 2 == 0 ? ReplaceDefaultPropTokens(evenNodeContent,
                    $"{rowIndex}{devIndex}{propIndex}") : ReplaceDefaultPropTokens(oddNodeContent,
                    $"{rowIndex}{devIndex}{propIndex}");
                lastPropRowAdded.ParentNode.InsertAfter(newNode, lastPropRowAdded);
            }

            return document;
        }

        private static List<HtmlNode> GetDevelopmentColumns(HtmlDocument document, int rowIndex)
        {
            var devContainer = document.DocumentNode.SelectSingleNode("//table[@id='" + Constants.EmailNotification.DevMainContainerId + "']");
            var devRow = devContainer?.SelectNodes(".//tr[@class='" + Constants.EmailNotification.DevRowClass + "']")[rowIndex];
            if (devRow == null)
            {
                return new List<HtmlNode>();
            }

            var devColumnContainer = devRow.SelectSingleNode(".//table[@class='" + Constants.EmailNotification.DevColumnContainerClass + "']");

            var devCols = devColumnContainer.SelectNodes(".//th[contains(@class,'" + Constants.EmailNotification.DevColumnClass + "')]").ToList();

            return devCols;
        }

        private static string ReplaceDefaultDevTokens(string html, string devIdentifier)
        {
            var sb = new StringBuilder(html);

            sb.Replace(Constants.EmailNotification.Tokens.DevelopmentImage,
                Constants.EmailNotification.Tokens.DevelopmentImage.Replace(Constants.EmailNotification.TokenEndDelimitator, devIdentifier + Constants.EmailNotification.TokenEndDelimitator)
            );

            sb.Replace(Constants.EmailNotification.Tokens.DevelopmentImageAlt,
                Constants.EmailNotification.Tokens.DevelopmentImageAlt.Replace(Constants.EmailNotification.TokenEndDelimitator, devIdentifier + Constants.EmailNotification.TokenEndDelimitator)
            );

            sb.Replace(Constants.EmailNotification.Tokens.DevelopmentLink,
                Constants.EmailNotification.Tokens.DevelopmentLink.Replace(Constants.EmailNotification.TokenEndDelimitator, devIdentifier + Constants.EmailNotification.TokenEndDelimitator)
            );

            sb.Replace(Constants.EmailNotification.Tokens.DevelopmentName,
                Constants.EmailNotification.Tokens.DevelopmentName.Replace(Constants.EmailNotification.TokenEndDelimitator, devIdentifier + Constants.EmailNotification.TokenEndDelimitator)
            );

            return sb.ToString();
        }

        private static string ReplaceDefaultPropTokens(string html, string propIdentifier)
        {
            var sb = new StringBuilder(html);

            sb.Replace(Constants.EmailNotification.Tokens.PropertyBeds,
                Constants.EmailNotification.Tokens.PropertyBeds.Replace(Constants.EmailNotification.TokenEndDelimitator, propIdentifier + Constants.EmailNotification.TokenEndDelimitator)
            );

            sb.Replace(Constants.EmailNotification.Tokens.PropertyLink,
                Constants.EmailNotification.Tokens.PropertyLink.Replace(Constants.EmailNotification.TokenEndDelimitator, propIdentifier + Constants.EmailNotification.TokenEndDelimitator)
            );

            sb.Replace(Constants.EmailNotification.Tokens.PropertyNr,
                Constants.EmailNotification.Tokens.PropertyNr.Replace(Constants.EmailNotification.TokenEndDelimitator, propIdentifier + Constants.EmailNotification.TokenEndDelimitator)
            );

            sb.Replace(Constants.EmailNotification.Tokens.PropertyPrice,
                Constants.EmailNotification.Tokens.PropertyPrice.Replace(Constants.EmailNotification.TokenEndDelimitator, propIdentifier + Constants.EmailNotification.TokenEndDelimitator)
            );

            return sb.ToString();
        }

        private void GenerateDevTokens(IDictionary<string, string> dynamicReplacements, string devTokenIdentifier, Item developmentPage)
        {
            var imageData = _notificationService.GetImageData(developmentPage,
                Templates.Pages.DevelopmentPage.Fields.SmallImage);

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.DevelopmentImage.Replace(Constants.EmailNotification.TokenEndDelimitator, devTokenIdentifier + Constants.EmailNotification.TokenEndDelimitator),
                imageData.Path.BuildUrl()
            );

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.DevelopmentLink.Replace(Constants.EmailNotification.TokenEndDelimitator, devTokenIdentifier + Constants.EmailNotification.TokenEndDelimitator),
                _notificationService.GetDevelopmentUrl(developmentPage.ID).BuildUrl()
            );

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.DevelopmentName.Replace(Constants.EmailNotification.TokenEndDelimitator, devTokenIdentifier + Constants.EmailNotification.TokenEndDelimitator),
                developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value
            );

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.DevelopmentImageAlt.Replace(Constants.EmailNotification.TokenEndDelimitator, devTokenIdentifier + Constants.EmailNotification.TokenEndDelimitator),
                imageData.Alt
            );
        }

        private void GeneratePropTokens(IDictionary<string, string> dynamicReplacements, PropertyItem prop, Item developmentPage, string propTokenIdentifier)
        {
            var price = SiteExtensions.FormatPrice(Convert.ToDecimal(prop.PropertyPrice));

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.PropertyBeds.Replace(Constants.EmailNotification.TokenEndDelimitator, propTokenIdentifier + Constants.EmailNotification.TokenEndDelimitator),
                prop.PropertyNoOfBedrooms.HasValue ? prop.PropertyNoOfBedrooms.Value.ToString() : string.Empty
            );

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.PropertyNr.Replace(Constants.EmailNotification.TokenEndDelimitator, propTokenIdentifier + Constants.EmailNotification.TokenEndDelimitator),
                prop.PropertyNumber
            );

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.PropertyLink.Replace(Constants.EmailNotification.TokenEndDelimitator, propTokenIdentifier + Constants.EmailNotification.TokenEndDelimitator),
                _notificationService.GetPropertyUrl(prop, developmentPage).BuildUrl()
            );

            dynamicReplacements.Add(
                Constants.EmailNotification.Tokens.PropertyPrice.Replace(Constants.EmailNotification.TokenEndDelimitator, propTokenIdentifier + Constants.EmailNotification.TokenEndDelimitator),
                price
            );
        }
    }
}