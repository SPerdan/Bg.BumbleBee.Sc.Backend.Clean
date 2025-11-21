using BG.Feature.Developments.Models.SitecoreForms;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Utils;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.MailNotifications.Models;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Processing;
using Sitecore.Links;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.Developments.Extension
{
    public static class DevelopmentItemHelper
    {
        public static bool CheckIfCheckboxFieldSet(this Item developmentPage, ID fieldId)
        {
            if (!developmentPage.Template.ID.Equals(Templates.Pages.DevelopmentPage.ID) ||
                developmentPage.Fields[fieldId] == null)
            {
                return false;
            }

            CheckboxField ckb = developmentPage.Fields[fieldId];

            return ckb.Checked;
        }

        #region Landing Form Public Methods

        public static LandingFormModel GetLandingFormSerializableModel(this LandingFormValues landingFomValues, Item emailMessageTemplateItem)
        {
            var model = new LandingFormModel();
            var gdprPostOption = false;
            if (landingFomValues == null)
            {
                return model;
            }
            model.Title = "";
            model.ReferenceId = Constants.RegisterInterestForm.NullValue;
            model.DevId = landingFomValues.DynamicDevelopmentId;
            model.DocDate = DateTime.Now.ToString(Constants.RegisterInterestForm.DateDocFormatter);
            model.Email = landingFomValues.EmailAddress;
            model.FirstName = landingFomValues.FirstName;
            model.Lastname = landingFomValues.Surname;
            model.Memo = GetMemoDataFromLandingForm(landingFomValues, emailMessageTemplateItem);
            model.Phone =
                landingFomValues.CheckBoxCallBack || landingFomValues.CheckboxRequestViewing
                    ? landingFomValues.PhoneNoMandatory
                    : landingFomValues.PhoneNoOpt;

            if (!string.IsNullOrWhiteSpace(landingFomValues.ContactTypeList))
            {
                model.GdprEmail = ContactTypeListContainsValue(Constants.GdprTypes.Email, landingFomValues.ContactTypeList);
                model.GdprPhone = ContactTypeListContainsValue(Constants.GdprTypes.Phone, landingFomValues.ContactTypeList);
                model.GdprText = ContactTypeListContainsValue(Constants.GdprTypes.Text, landingFomValues.ContactTypeList);
                model.GdprPost = ContactTypeListContainsValue(Constants.GdprTypes.Post, landingFomValues.ContactTypeList);

                if (ContactTypeListContainsValue(Constants.GdprTypes.Post, landingFomValues.ContactTypeList))
                {
                    gdprPostOption = true;
                }
            }
            else
            {
                model.GdprEmail = false;
                model.GdprPhone = false;
                model.GdprText = false;
                model.GdprPost = false;
            }
            // Check if User has requested a brochure or opted may be contacted by post in GDPR
            // Business has agreed to update the contact address if it was provided by the user.
            if (gdprPostOption)
            {
                if (!string.IsNullOrWhiteSpace(landingFomValues.FirstAddressLine))
                {
                    model.FirstAddressLine = landingFomValues.FirstAddressLine;
                    if (!string.IsNullOrWhiteSpace(landingFomValues.Town))
                        model.TownCity = landingFomValues.Town;
                    if (!string.IsNullOrWhiteSpace(landingFomValues.Postcode))
                        model.Postcode = landingFomValues.Postcode;
                    if (!string.IsNullOrWhiteSpace(landingFomValues.Countries))
                        model.Country = landingFomValues.Countries;
                    if (!string.IsNullOrWhiteSpace(landingFomValues.SecondAddressLine))
                        model.SecondAddressLine = landingFomValues.SecondAddressLine;
                    if (!string.IsNullOrWhiteSpace(landingFomValues.County))
                        model.County = landingFomValues.County;
                }
            } else if (landingFomValues.CheckboxRequestBrochure)
            {
                if (!string.IsNullOrWhiteSpace(landingFomValues.BrochurePostcode)) {
                    model.Postcode = landingFomValues.BrochurePostcode;
                }
            }

            model.TrackTag = landingFomValues.TrackingDetails;
            model.GdprpPptcDate = model.DocDate;
            model.RecommendFriendEmail = landingFomValues.RecommendFriendEmail;
            model.GAClientID = landingFomValues.GAClientID;

            return model;
        }

        #endregion Landing Form Public Methods

        #region Register Interest Public Methods

        public static RequestInterestModel GetRegisterInterestSerializableModel(
            this RegisterInterestFormValues registerInterestFomValues)
        {
            var model = new RequestInterestModel();
            var gdprPostOption = false;
            if (registerInterestFomValues == null)
            {
                return model;
            }

            model.Title = "";
            model.ReferenceId = Constants.RegisterInterestForm.NullValue;
            model.DevId = registerInterestFomValues.DynamicDevelopmentId;
            model.DocDate = DateTime.Now.ToString(Constants.RegisterInterestForm.DateDocFormatter);
            model.Email = registerInterestFomValues.EmailAddress;
            model.FirstName = registerInterestFomValues.FirstName;
            model.Lastname = registerInterestFomValues.Surname;
            model.Memo = GetMemoDataFromRegisterInterestForm(registerInterestFomValues);
            model.Phone =
                registerInterestFomValues.CheckBoxCallBack || registerInterestFomValues.CheckboxRequestViewing
                    ? registerInterestFomValues.PhoneNoMandatory
                    : registerInterestFomValues.PhoneNoOpt;

            if (!string.IsNullOrWhiteSpace(registerInterestFomValues.ContactTypeList))
            {
                model.GdprEmail = ContactTypeListContainsValue(Constants.GdprTypes.Email, registerInterestFomValues.ContactTypeList);
                model.GdprPhone = ContactTypeListContainsValue(Constants.GdprTypes.Phone, registerInterestFomValues.ContactTypeList);
                model.GdprText = ContactTypeListContainsValue(Constants.GdprTypes.Text, registerInterestFomValues.ContactTypeList);
                model.GdprPost = ContactTypeListContainsValue(Constants.GdprTypes.Post, registerInterestFomValues.ContactTypeList);

                if (ContactTypeListContainsValue(Constants.GdprTypes.Post, registerInterestFomValues.ContactTypeList))
                {
                    gdprPostOption = true;
                }
            }
            else
            {
                model.GdprEmail = false;
                model.GdprPhone = false;
                model.GdprText = false;
                model.GdprPost = false;
            }
            // Check if User has requested a brochure or opted may be contacted by post in GDPR
            // Business has agreed to update the contact address if it was provided by the user.
            if (gdprPostOption)
            {
                if (!string.IsNullOrWhiteSpace(registerInterestFomValues.FirstAddressLine))
                {
                    model.FirstAddressLine = registerInterestFomValues.FirstAddressLine;
                    if (!string.IsNullOrWhiteSpace(registerInterestFomValues.Town))
                        model.TownCity = registerInterestFomValues.Town;
                    if (!string.IsNullOrWhiteSpace(registerInterestFomValues.Postcode))
                        model.Postcode = registerInterestFomValues.Postcode;
                    if (!string.IsNullOrWhiteSpace(registerInterestFomValues.Countries))
                        model.Country = registerInterestFomValues.Countries;
                    if (!string.IsNullOrWhiteSpace(registerInterestFomValues.SecondAddressLine))
                        model.SecondAddressLine = registerInterestFomValues.SecondAddressLine;
                    if (!string.IsNullOrWhiteSpace(registerInterestFomValues.County))
                        model.County = registerInterestFomValues.County;
                }
            } else if (registerInterestFomValues.CheckboxRequestBrochure)
            {
                if (!string.IsNullOrWhiteSpace(registerInterestFomValues.BrochurePostcode))
                {
                    model.Postcode = registerInterestFomValues.BrochurePostcode;
                }
            }

            model.TrackTag = registerInterestFomValues.TrackingDetails;
            model.GdprpPptcDate = model.DocDate;
            model.RecommendFriendEmail = registerInterestFomValues.RecommendFriendEmail;
            model.GAClientID = registerInterestFomValues.GAClientID;

            return model;
        }

        public static EmailMessage GetEmailDataModel(RegisterInterestFormValues formValues)
        {
            var emailTemplatePath = Sitecore.Configuration.Settings.GetSetting(Constants.RegisterInterestForm.RegisterInterestEmailTemplateSetting);
            var emailMessageTemplateItem = ItemExtensions.GetItemByPath(emailTemplatePath, false);

            var bodyRichTextHtmlValue = emailMessageTemplateItem[Templates.RegisterInterestFormEmailTemplate.Fields.BodyRichText];
            var emailTemplateSubjectValue = emailMessageTemplateItem[Templates.RegisterInterestFormEmailTemplate.Fields.Subject];
            var emailTemplateFromValue = emailMessageTemplateItem[Templates.RegisterInterestFormEmailTemplate.Fields.From];
            var emailBodyText = emailMessageTemplateItem[Templates.RegisterInterestFormEmailTemplate.Fields.BodyText];

            var bodyRichText = string.Empty;

            if (!string.IsNullOrWhiteSpace(bodyRichTextHtmlValue))
            {
                bodyRichText = BuildHtmlBody(formValues, bodyRichTextHtmlValue, emailTemplateSubjectValue, emailTemplateFromValue, emailMessageTemplateItem);
            }

            var messageModel = new EmailMessage()
            {
                Subject = emailTemplateSubjectValue,
                From = emailTemplateFromValue,
                To = formValues.DevelopmentEmail,
                BodyRichText = bodyRichText,
                BodyText = emailBodyText
            };

            return messageModel;
        }

        public static EmailMessage GetEmailErrorDataModel(LandingFormValues formValues, Item errorEmailMessageTemplateItem, Item userEmailMessageTemplateItem)
        {
            var bodyRichTextHtmlValue = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.BodyRichText];
            var emailTemplateSubjectValue = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.Subject];
            var emailTemplateFromValue = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.From];
            var emailTemplateToValue = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.To];
            var emailBodyText = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.BodyText];

            var bodyRichText = string.Empty;

            if (!string.IsNullOrWhiteSpace(bodyRichTextHtmlValue))
            {
                bodyRichText = BuildHtmlBody(formValues, bodyRichTextHtmlValue, emailTemplateSubjectValue, emailTemplateFromValue, emailTemplateToValue, errorEmailMessageTemplateItem, userEmailMessageTemplateItem);
            }

            var messageModel = new EmailMessage()
            {
                Subject = emailTemplateSubjectValue,
                From = emailTemplateFromValue,
                To = emailTemplateToValue,
                BodyRichText = bodyRichText,
                BodyText = emailBodyText
            };

            return messageModel;
        }

        private static string BuildHtmlBody(RegisterInterestFormValues formValues, string bodyRichText, string subjectValue, string fromValue, Item emailTemplate)
        {
            var theCustomerDidNotOrderBrochure = emailTemplate[Templates.RegisterInterestFormEmailTemplate.Fields.TheCustomerDidNotOrderBrochure];
            var noTrackingDetails = emailTemplate[Templates.RegisterInterestFormEmailTemplate.Fields.NoTrackingDetails];
            var optionNotSelected = emailTemplate[Templates.RegisterInterestFormEmailTemplate.Fields.OptionNotSelected];
            var personCommented = emailTemplate[Templates.RegisterInterestFormEmailTemplate.Fields.PersonCommented];
            var recommendFriendMissing = emailTemplate[Templates.RegisterInterestFormEmailTemplate.Fields.NoRecommnedAFriendEmail];
            var viewingTimeOfDayTitle = emailTemplate[Templates.RegisterInterestFormEmailTemplate.Fields.ViewingTimeOfDayTitle];
            var bestTimeToCallTitle = emailTemplate[Templates.RegisterInterestFormEmailTemplate.Fields.BestTimeToCallTitle];

            var memo = new StringBuilder();
            if (ContactTypeListContainsValue(Constants.GdprTypes.Post, formValues.ContactTypeList))
            {
                GetRegisterInterestRequestAddressData(formValues, memo);
            }
            else
            {
                memo.Append(Constants.NotApplicable);
            }

            var replacements = new Dictionary<string, string> {
                {Constants.RegisterInterestForm.FromToken, fromValue },
                {Constants.RegisterInterestForm.EmailSentDateToken, $"{DateTime.Now:dd MMMM yyyy hh:mm}"},
                {Constants.RegisterInterestForm.ToToken, formValues.DevelopmentEmail },
                {Constants.RegisterInterestForm.SubjectToken, subjectValue },
                {Constants.RegisterInterestForm.DevelopmentNameToken, formValues.DevelopmentMarketingName },
                {Constants.RegisterInterestForm.DevelopmentIdToken, formValues.DynamicDevelopmentId ?? string.Empty },
                {Constants.RegisterInterestForm.PhaseDetailsToken, formValues.PhaseMarketingName??string.Empty },
                {
                    Constants.RegisterInterestForm.PropertyDetailsToken,
                    $"{formValues.PropertySiteCode} {formValues.PropertyPlotCode}"
                },
                {
                    Constants.RegisterInterestForm.CustomerNameToken,
                    $"{formValues.FirstName} {formValues.Surname}"
                },
                {Constants.RegisterInterestForm.CustomerEmailAddressMailToToken, formValues.EmailAddress },
                {Constants.RegisterInterestForm.CustomerEmailAddressToken, formValues.EmailAddress },
                {
                    Constants.RegisterInterestForm.CustomerPhoneNumberToken,
                    string.IsNullOrWhiteSpace(formValues.PhoneNoMandatory)? formValues.PhoneNoOpt:formValues.PhoneNoMandatory
                },
                {
                    Constants.RegisterInterestForm.MessageToken,
                    $"{GetMemoDataFromRegisterInterestForm(formValues)}"
                },
                {Constants.RegisterInterestForm.ViewingDateToken, formValues.ArrangeViewingDate },
                {Constants.RegisterInterestForm.ViewingCallbackTimeToken, formValues.CallbackTimeRadioButtons },
                {Constants.RegisterInterestForm.BrochuresToken,
                    formValues.CheckboxRequestBrochure.Equals(false) ? theCustomerDidNotOrderBrochure : formValues.Brochure
                },
                {
                    Constants.RegisterInterestForm.ContactByEmailValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsEmail)
                },
                {
                    Constants.RegisterInterestForm.ContactByPhoneValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsPhone)
                },
                {
                    Constants.RegisterInterestForm.ContactByPostValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsPost)
                },
                {
                    Constants.RegisterInterestForm.ContactByTextValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsText)
                },
                {Constants.RegisterInterestForm.UrlToken, formValues.CurrentPageUrl  },
                {
                    Constants.RegisterInterestForm.TrackingDetailsToken,
                    !string.IsNullOrWhiteSpace(formValues.TrackingDetails) ? formValues.TrackingDetails : noTrackingDetails
                },
                {
                    Constants.RegisterInterestForm.HideSectionViewing,
                    formValues.CheckboxRequestViewing.Equals(false) ? Constants.RegisterInterestForm.HideInlineStyle : " "
                },
                {
                    Constants.RegisterInterestForm.ShowNoOptionSelectedSectionViewing,
                    formValues.CheckboxRequestViewing.Equals(false) ? " " : Constants.RegisterInterestForm.HideInlineStyle
                },
                {
                    Constants.RegisterInterestForm.ViewingVisitType,
                    formValues.CheckboxRequestViewing.Equals(false) ? " " : formValues.VisitType.ToLower().Contains(Constants.VisitType.Site) ? Constants.VisitType.SiteTour : Constants.VisitType.VirtualTour
                },
                {
                    Constants.RegisterInterestForm.HideSectionCallBack,
                    formValues.CheckBoxCallBack.Equals(false) ? Constants.RegisterInterestForm.HideInlineStyle : " "
                },
                {
                    Constants.RegisterInterestForm.ShowNoOptionSelectedSectionCallBack,
                    formValues.CheckBoxCallBack.Equals(false) ? " " : Constants.RegisterInterestForm.HideInlineStyle
                },
                {
                    Constants.RegisterInterestForm.OptionNotSelected, optionNotSelected
                },
                {
                    Constants.RegisterInterestForm.RecommendAFriendEmail, string.IsNullOrWhiteSpace(formValues.RecommendFriendEmail) ? recommendFriendMissing : formValues.RecommendFriendEmail
                },
                {
                    Constants.RegisterInterestForm.ContactFullAddressToken, memo.ToString()
                }
            };
            if (formValues.CheckboxRequestViewing.Equals(true))
            {
                replacements.Add(Constants.RegisterInterestForm.ViewingRadioButtonTitle, viewingTimeOfDayTitle);
            }


            return bodyRichText.ReplaceKeywords(replacements);
        }

        private static string BuildHtmlBody(LandingFormValues formValues, string bodyRichText, string subjectValue, string fromValue, string toValue, Item errorEmailMessageTemplateItem, Item userEmailMessageTemplateItem)
        {
            var theCustomerDidNotOrderBrochure = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.TheCustomerDidNotOrderBrochure];
            var noTrackingDetails = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.NoTrackingDetails];
            var optionNotSelected = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.OptionNotSelected];
            var recommendFriendMissing = errorEmailMessageTemplateItem[Templates.DynamicsErrorTemplate.Fields.NoRecommnedAFriendEmail];

            var memo = new StringBuilder();
            if ((ContactTypeListContainsValue(Constants.GdprTypes.Post, formValues.ContactTypeList)))
            {
                GetLandingFormAddressData(formValues, memo);
            }
            else
            {
                memo.Append(Constants.NotApplicable);
            }

            var replacements = new Dictionary<string, string> {
                {Constants.LandingPageForm.FromToken, fromValue },
                {Constants.LandingPageForm.EmailSentDateToken, $"{DateTime.Now:dd MMMM yyyy hh:mm}"},
                {Constants.LandingPageForm.ToToken, toValue },
                {Constants.LandingPageForm.SubjectToken, subjectValue },
                {Constants.LandingPageForm.DevelopmentNameToken, formValues.DevelopmentMarketingName },
                {Constants.LandingPageForm.DevelopmentIdToken, formValues.DynamicDevelopmentId ?? string.Empty },
                {Constants.LandingPageForm.PhaseDetailsToken, formValues.PhaseMarketingName??string.Empty },
                {
                    Constants.LandingPageForm.PropertyDetailsToken,
                    $"{formValues.PropertySiteCode} {formValues.PropertyPlotCode}"
                },
                {
                    Constants.LandingPageForm.CustomerNameToken,
                    $"{formValues.FirstName} {formValues.Surname}"
                },
                {Constants.LandingPageForm.CustomerEmailAddressMailToToken, formValues.EmailAddress },
                {Constants.LandingPageForm.CustomerEmailAddressToken, formValues.EmailAddress },
                {
                    Constants.LandingPageForm.CustomerPhoneNumberToken,
                    string.IsNullOrWhiteSpace(formValues.PhoneNoMandatory)? formValues.PhoneNoOpt:formValues.PhoneNoMandatory
                },
                {
                    Constants.LandingPageForm.MessageToken,
                    $"{GetMemoDataFromLandingForm(formValues, userEmailMessageTemplateItem)}"
                },
                {Constants.LandingPageForm.ViewingDateToken, formValues.ArrangeViewingDate },
                {Constants.LandingPageForm.ViewingCallbackTimeToken, formValues.CallbackTimeRadioButtons },
                {Constants.LandingPageForm.BrochuresToken,
                    formValues.CheckboxRequestBrochure.Equals(false) ? theCustomerDidNotOrderBrochure : formValues.Brochure
                },
                {
                    Constants.LandingPageForm.ContactByEmailValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsEmail)
                },
                {
                    Constants.LandingPageForm.ContactByPhoneValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsPhone)
                },
                {
                    Constants.LandingPageForm.ContactByPostValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsPost)
                },
                {
                    Constants.LandingPageForm.ContactByTextValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsText)
                },
                {Constants.LandingPageForm.UrlToken, formValues.CurrentPageUrl  },
                {
                    Constants.LandingPageForm.TrackingDetailsToken,
                    !string.IsNullOrWhiteSpace(formValues.TrackingDetails) ? formValues.TrackingDetails : noTrackingDetails
                },
                {
                    Constants.LandingPageForm.HideSectionViewing,
                    formValues.CheckboxRequestViewing.Equals(false) ? Constants.RegisterInterestForm.HideInlineStyle : " "
                },
                {
                    Constants.LandingPageForm.ShowNoOptionSelectedSectionViewing,
                    formValues.CheckboxRequestViewing.Equals(false) ? " " : Constants.RegisterInterestForm.HideInlineStyle
                },
                {
                    Constants.LandingPageForm.ViewingVisitType,
                    formValues.CheckboxRequestViewing.Equals(false) ? " " : formValues.VisitType.ToLower().Contains(Constants.VisitType.Site) ? Constants.VisitType.SiteTour : Constants.VisitType.VirtualTour
                },
                {
                    Constants.LandingPageForm.HideSectionCallBack,
                    formValues.CheckBoxCallBack.Equals(false) ? Constants.RegisterInterestForm.HideInlineStyle : " "
                },
                {
                    Constants.LandingPageForm.ShowNoOptionSelectedSectionCallBack,
                    formValues.CheckBoxCallBack.Equals(false) ? " " : Constants.RegisterInterestForm.HideInlineStyle
                },
                {
                    Constants.LandingPageForm.OptionNotSelected, optionNotSelected
                },
                {
                    Constants.LandingPageForm.RecommendAFriendEmail, string.IsNullOrWhiteSpace(formValues.RecommendFriendEmail) ? recommendFriendMissing : formValues.RecommendFriendEmail
                },
                {
                    Constants.LandingPageForm.ContactFullAddressToken, memo.ToString()
                }
            };

            return bodyRichText.ReplaceKeywords(replacements);
        }

        public static EmailUserMessage GetEmailUserDataModel(RegisterInterestFormValues formValues, FormSubmitContext formSubmitContext)
        {
            var emailTemplatePath = Sitecore.Configuration.Settings.GetSetting(Constants.RegisterInterestForm.RegisterInterestUserEmailTemplateSetting);
            var emailMessageTemplateItem = ItemExtensions.GetItemByPath(emailTemplatePath, false);

            var bodyRichTextHtmlValue = emailMessageTemplateItem[Templates.RegisterInterestUserFormEmailTemplate.Fields.BodyRichText];
            var emailTemplateSubjectValue = emailMessageTemplateItem[Templates.RegisterInterestUserFormEmailTemplate.Fields.Subject];
            var emailTemplateFromValue = emailMessageTemplateItem[Templates.RegisterInterestUserFormEmailTemplate.Fields.From];
            var emailBodyText = emailMessageTemplateItem[Templates.RegisterInterestUserFormEmailTemplate.Fields.BodyText];
            var emailBCC = emailMessageTemplateItem[Templates.RegisterInterestUserFormEmailTemplate.Fields.BCC];
            var sendEmailToUser = ((CheckboxField)emailMessageTemplateItem?.Fields[Templates.RegisterInterestUserFormEmailTemplate.Fields.SendingMailToUser]).Checked;

            var bodyRichText = string.Empty;
            if (!string.IsNullOrWhiteSpace(bodyRichTextHtmlValue))
            {
                bodyRichText = BuildUserHtmlBody(formValues, bodyRichTextHtmlValue, emailMessageTemplateItem, formSubmitContext);
            }

            var messageModel = new EmailUserMessage()
            {
                Subject = emailTemplateSubjectValue,
                From = emailTemplateFromValue,
                To = formValues.EmailAddress,
                BodyRichText = bodyRichText,
                BodyText = emailBodyText,
                BCC = emailBCC,
                SendingMailToUser = !String.IsNullOrEmpty(bodyRichText) && sendEmailToUser
            };

            return messageModel;
        }

        public static EmailUserMessage GetEmailUserDataModel(LandingFormValues formValues, FormSubmitContext formSubmitContext, Item emailMessageTemplateItem, bool isDefaultTemplate)
        {
            var bodyRichTextHtmlValue = emailMessageTemplateItem[Templates.UserEmailTemplate.Fields.BodyRichText];
            var emailTemplateSubjectValue = emailMessageTemplateItem[Templates.UserEmailTemplate.Fields.Subject];
            var emailTemplateFromValue = emailMessageTemplateItem[Templates.UserEmailTemplate.Fields.From];
            var emailBodyText = emailMessageTemplateItem[Templates.UserEmailTemplate.Fields.BodyText];
            var emailBCC = emailMessageTemplateItem[Templates.UserEmailTemplate.Fields.BCC];
            var sendEmailToUser = ((CheckboxField)emailMessageTemplateItem?.Fields[Templates.UserEmailTemplate.Fields.SendingMailToUser]).Checked;

            var bodyRichText = string.Empty;

            if (!string.IsNullOrWhiteSpace(bodyRichTextHtmlValue))
            {
                bodyRichText = BuildUserHtmlBody(formValues, bodyRichTextHtmlValue, emailMessageTemplateItem, formSubmitContext);
            }

            EmailUserMessage messageModel = null;
            var bcc = emailMessageTemplateItem[Templates.UserEmailTemplate.Fields.BCC];

            if (isDefaultTemplate && !string.IsNullOrWhiteSpace(bcc))
            {
                if (sendEmailToUser)
                {
                    messageModel = new EmailUserMessage()
                    {
                        Subject = emailTemplateSubjectValue,
                        From = emailTemplateFromValue,
                        To = bcc,
                        BodyRichText = bodyRichText,
                        BodyText = emailBodyText,
                        BCC = emailBCC,
                        SendingMailToUser = sendEmailToUser
                    };
                }
            }
            else
            {
                messageModel = new EmailUserMessage()
                {
                    Subject = emailTemplateSubjectValue,
                    From = emailTemplateFromValue,
                    To = formValues.EmailAddress,
                    BodyRichText = bodyRichText,
                    BodyText = emailBodyText,
                    BCC = emailBCC,
                    SendingMailToUser = !String.IsNullOrEmpty(bodyRichText) && sendEmailToUser
                };
            }

            return messageModel;
        }

        private static string BuildUserHtmlBody(LandingFormValues formValues, string bodyRichText, Item emailTemplate, FormSubmitContext formSubmitContext)
        {
            var currentItem = Sitecore.Context.Database.GetItem(formValues.Item.ID);
            if (currentItem == null)
            {
                return string.Empty;
            }

            var developmentItem = GetDevelopmentItem(currentItem);
            var developmentsService = GetDevelopmentsService();
            var developmentsRepository = GetDevelopmentsRepository();
            var mediaItemExtensions = GetMediaItemExtensions();
            var developmentStatus = developmentsRepository.SearchDevelopmentStatusById(developmentItem.ID.ToString());
            var development = developmentsService?.GetDevelopmentById(developmentItem.ID.ToString(), Constants.DevelopmentsListStatus.Default, developmentStatus);
            Image brandImage = null;
            var isDevelopmentPage = false;

            if (development != null)
            {
                isDevelopmentPage = true;
                brandImage = development.Brand.BrandImage;
            }

            var fullUrl = Sitecore.Web.WebUtil.GetFullUrl(string.Empty);

            Item developmentsSubMenus = ItemExtensions.GetItemByPath(Constants.SubmenuDevelopmentPaths.DevelopmentsMenuSettingsPath);
            var propertiesSubMenu = developmentsSubMenus.GetChildren().FirstOrDefault(x => x.Name.ToLower() == "properties")?.ID.ToShortID();
            var propertiesSubMenuLink = "#" + Foundation.BumbleBeeScSettings.Constants.AnchorLinks.AnchorPrefix + propertiesSubMenu;
            var propertiesLink = $"{fullUrl}{LinkManager.GetItemUrl(developmentItem)}{propertiesSubMenuLink}";
            var termsAndConditionsLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.UserEmailTemplate.Fields.TermsAndConditionsLink)}";
            var privacyPolicyLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.UserEmailTemplate.Fields.PrivacyPolicyLink)}";
            var ourVisionImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.UserEmailTemplate.Fields.OurVisionImage);
            var accessMyHomeLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.UserEmailTemplate.Fields.AccessMyHomeLink)}";
            var myHomeCreateAccountLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.UserEmailTemplate.Fields.MyHomeCreateAccountLink)}";
            var signInLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.UserEmailTemplate.Fields.SignInLink)}";
            var unsubscribeLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.UserEmailTemplate.Fields.UnsubscribeLink)}";
            var ourVisionLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.UserEmailTemplate.Fields.OurVisionLink)}";
            var footerLogoImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.UserEmailTemplate.Fields.FooterLogoImage);
            var footerLogoLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.UserEmailTemplate.Fields.FooterLogoLink)}";
            var logoLink = isDevelopmentPage ? $"{fullUrl}{development.Brand.Url}" : footerLogoLink;
            var dictionaryExtension = GetDictionaryService();
            var developmentAddress = isDevelopmentPage ? development.Address : string.Empty;
            var developmentSearchName = isDevelopmentPage ? development.Name : string.Empty;
            string developmentPropertyType = string.Empty;
            if (isDevelopmentPage && developmentStatus != null)
            {
                developmentPropertyType = developmentStatus.Equals(Constants.DevelopmentsListStatus.Forthcoming)
                                                        ? dictionaryExtension.Dictionary(Constants.Development.NoPropertiesMessageDevelopmentList, Constants.Development.NoPropertiesText)
                                                        : development.PropertyTypes;
            }
            var developmentViewButtonLink = isDevelopmentPage ? $"{fullUrl}{development.ViewDevelopmentButton.Url}" : string.Empty;
            var accessMyHomeImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.UserEmailTemplate.Fields.AccessMyHomeImage);
            var searchAndAlertsImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.UserEmailTemplate.Fields.SearchAndAlertsImage);
            var savedPropertiesImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.UserEmailTemplate.Fields.SavedPropertiesImage);
            var mortgageCalculatorImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.UserEmailTemplate.Fields.MortgageCalculatorImage);
            var myHomeSignInImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.UserEmailTemplate.Fields.MyHomeSignInImage);

            var brandImageLink = isDevelopmentPage ? development.Brand.Url : footerLogoLink;
            var disclaimerItem = Context.Database.GetItem(Templates.Disclaimer.ID);
            var disclaimerHeader = disclaimerItem[Templates.Disclaimer.Fields.DisclaimerHeader];
            var disclaimer = disclaimerItem[Templates.Disclaimer.Fields.GenericHTML];

            var marketingTrackingTokenStatic = string.Empty;
            var marketingTrackingTokenDynamic = string.Empty;
            if (developmentsService != null)
            {
                var marketingTrackingValue = developmentsService.GetMarketingTrackingData(formSubmitContext);
                marketingTrackingTokenStatic = '?' + marketingTrackingValue;
                marketingTrackingTokenDynamic = '&' + marketingTrackingValue;
            }

            var replacements = new Dictionary<string, string> {
                {Constants.LandingPageForm.FirstName,  $"{formValues.FirstName}"},
                {Constants.LandingPageForm.LastName,  $"{formValues.Surname}"},
                {Constants.LandingPageForm.DevelopmentSearchImage, isDevelopmentPage ? development.PreviewImage.Path : string.Empty},
                {Constants.LandingPageForm.DevelopmentSearchImageAlt, isDevelopmentPage ? development.PreviewImage.Alt : string.Empty},
                {Constants.LandingPageForm.DevelopmentNameForThankYouMessage,
                                                GetDevelopmentNameForThankYouMessage(currentItem, currentItem[Templates.Pages.DevelopmentPage.Fields.PageTitle],
                                                formValues.DevelopmentMarketingName)},
                {Constants.LandingPageForm.DevelopmentNameToken, $"{formValues.DevelopmentMarketingName}"},
                {Constants.LandingPageForm.PropertiesTableUrl, propertiesLink},
                {Constants.LandingPageForm.PropertiesTableButtonLabel, isDevelopmentPage ? development.ViewPropertiesButtonLabel : string.Empty},
                {Constants.LandingPageForm.BrandLogo, brandImage != null ? brandImage.Path : footerLogoImage},
                {Constants.LandingPageForm.BrandLogoAlt, brandImage != null ? brandImage.Alt : string.Empty},
                {Constants.LandingPageForm.AccessMyHomeLink, accessMyHomeLink},
                {Constants.LandingPageForm.DevelopmentAddress, developmentAddress},
                {Constants.LandingPageForm.OurVisionLogo, ourVisionImage},
                {Constants.LandingPageForm.DisclaimerHeader, disclaimerHeader},
                {Constants.LandingPageForm.Disclaimer, disclaimer},
                {Constants.LandingPageForm.AccessMyHomeImage, accessMyHomeImage},
                {Constants.LandingPageForm.MyHomeSignInImage, myHomeSignInImage},
                {Constants.LandingPageForm.TermsAndConditionsLink, termsAndConditionsLink},
                {Constants.LandingPageForm.PrivacyPolicyLink, privacyPolicyLink},
                {Constants.LandingPageForm.PropertyType, developmentPropertyType},
                {Constants.LandingPageForm.PropertyPrice, isDevelopmentPage ? development.PriceRange : string.Empty},
                {Constants.LandingPageForm.MyHomeCreateAccountLink, myHomeCreateAccountLink},
                {Constants.LandingPageForm.SignInLink, signInLink},
                {Constants.LandingPageForm.UnsubscribeLink, unsubscribeLink},
                {Constants.LandingPageForm.OurVisionLink, ourVisionLink},
                {Constants.LandingPageForm.LogoLink, logoLink},
                {Constants.LandingPageForm.SearchAndAlertsImage, searchAndAlertsImage},
                {Constants.LandingPageForm.SavedPropertiesImage, savedPropertiesImage},
                {Constants.LandingPageForm.MortgageCalculatorImage, mortgageCalculatorImage},
                {Constants.LandingPageForm.ViewPropertiesButton, isDevelopmentPage ? GetViewPropertiesButton(development.ViewPropertiesButtonLabel, propertiesLink) : string.Empty},
                {Constants.LandingPageForm.ViewDevelopment, developmentViewButtonLink},
                {
                    Constants.LandingPageForm.RegisterInterestLeftData,
                     $"{GetUserMemoDataFromLandingForm(formValues, emailTemplate)}"
                },
                {
                    Constants.LandingPageForm.ContactByEmailValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.LandingPageForm.ContactTypeIsEmail)
                },
                {
                    Constants.LandingPageForm.ContactByPhoneValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.LandingPageForm.ContactTypeIsPhone)
                },
                {
                    Constants.LandingPageForm.ContactByPostValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.LandingPageForm.ContactTypeIsPost)
                },
                {
                    Constants.LandingPageForm.ContactByTextValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.LandingPageForm.ContactTypeIsText)
                },
                {
                    Constants.EmailNotification.Tokens.MarketingTrackingTokenStatic,
                    marketingTrackingTokenStatic
                },
                {
                    Constants.EmailNotification.Tokens.MarketingTrackingTokenDynamic,
                    marketingTrackingTokenDynamic
                }
            };

            return bodyRichText.ReplaceKeywords(replacements);
        }

        private static string BuildUserHtmlBody(RegisterInterestFormValues formValues, string bodyRichText, Item emailTemplate, FormSubmitContext formSubmitContext)
        {
            var currentItem = Sitecore.Context.Database.GetItem(formValues.Item.ID);
            if (currentItem == null)
            {
                return String.Empty;
            }

            var developmentItem = GetDevelopmentItem(currentItem);
            var developmentsService = GetDevelopmentsService();
            var developmentsRepository = GetDevelopmentsRepository();
            var mediaItemExtensions = GetMediaItemExtensions();
            var developmentStatus = developmentsRepository.SearchDevelopmentStatusById(developmentItem.ID.ToString());
            var development = developmentsService?.GetDevelopmentById(developmentItem.ID.ToString(), Constants.DevelopmentsListStatus.Default, developmentStatus);

            if (development == null)
            {
                return String.Empty;
            }

            var fullUrl = Sitecore.Web.WebUtil.GetFullUrl(String.Empty);

            Item developmentsSubMenus = ItemExtensions.GetItemByPath(Constants.SubmenuDevelopmentPaths.DevelopmentsMenuSettingsPath);
            var propertiesSubMenu = developmentsSubMenus.GetChildren().FirstOrDefault(x => x.Name.ToLower() == "properties")?.ID.ToShortID();
            var propertiesSubMenuLink = "#" + Foundation.BumbleBeeScSettings.Constants.AnchorLinks.AnchorPrefix + propertiesSubMenu;
            var propertiesLink = $"{fullUrl}{LinkManager.GetItemUrl(developmentItem)}{propertiesSubMenuLink}";
            var termsAndConditionsLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.RegisterInterestUserFormEmailTemplate.Fields.TermsAndConditionsLink)}";
            var privacyPolicyLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.RegisterInterestUserFormEmailTemplate.Fields.PrivacyPolicyLink)}";
            var ourVisionImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.RegisterInterestUserFormEmailTemplate.Fields.OurVisionImage);
            var accessMyHomeLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.RegisterInterestUserFormEmailTemplate.Fields.AccessMyHomeLink)}";
            var myHomeCreateAccountLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.RegisterInterestUserFormEmailTemplate.Fields.MyHomeCreateAccountLink)}";
            var signInLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.RegisterInterestUserFormEmailTemplate.Fields.SignInLink)}";
            var unsubscribeLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.RegisterInterestUserFormEmailTemplate.Fields.UnsubscribeLink)}";
            var ourVisionLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.RegisterInterestUserFormEmailTemplate.Fields.OurVisionLink)}";
            var logoLink = $"{fullUrl}{development.Brand.Url}";

            var dictionaryExtension = GetDictionaryService();
            var developmentSearchLogo = development.PreviewImage;
            var developmentAddress = development.Address;
            var developmentSearchName = development.Name;
            var developmentPropertyType = developmentStatus.Equals(Constants.DevelopmentsListStatus.Forthcoming) ? dictionaryExtension.Dictionary(Constants.Development.NoPropertiesMessageDevelopmentList, Constants.Development.NoPropertiesText) : development.PropertyTypes;
            var developmentViewButtonLink = $"{fullUrl}{development.ViewDevelopmentButton.Url}";

            var accessMyHomeImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.RegisterInterestUserFormEmailTemplate.Fields.AccessMyHomeImage);
            var searchAndAlertsImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.RegisterInterestUserFormEmailTemplate.Fields.SearchAndAlertsImage);
            var savedPropertiesImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.RegisterInterestUserFormEmailTemplate.Fields.SavedPropertiesImage);
            var mortgageCalculatorImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.RegisterInterestUserFormEmailTemplate.Fields.MortgageCalculatorImage);
            var myHomeSignInImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.RegisterInterestUserFormEmailTemplate.Fields.MyHomeSignInImage);
            var brandImage = development.Brand.BrandImage;
            var brandImageLink = development.Brand.Url;
            var disclaimerItem = Sitecore.Context.Database.GetItem(Templates.Disclaimer.ID);
            var disclaimerHeader = disclaimerItem[Templates.Disclaimer.Fields.DisclaimerHeader];
            var disclaimer = disclaimerItem[Templates.Disclaimer.Fields.GenericHTML];

            var marketingTrackingValue = developmentsService.GetMarketingTrackingData(formSubmitContext);
            var marketingTrackingTokenStatic = '?' + marketingTrackingValue;
            var marketingTrackingTokenDynamic = '&' + marketingTrackingValue;

            var replacements = new Dictionary<string, string> {
                {Constants.RegisterInterestForm.FirstName,  $"{formValues.FirstName}"},
                {Constants.RegisterInterestForm.LastName,  $"{formValues.Surname}"},
                {Constants.RegisterInterestForm.DevelopmentSearchImage,  development.PreviewImage.Path},
                {Constants.RegisterInterestForm.DevelopmentSearchImageAlt,  development.PreviewImage.Alt},
                {Constants.RegisterInterestForm.DevelopmentNameForThankYouMessage,  GetDevelopmentNameForThankYouMessage(currentItem, currentItem[Templates.Pages.DevelopmentPage.Fields.PageTitle], formValues.DevelopmentMarketingName)},
                {Constants.RegisterInterestForm.DevelopmentNameToken, $"{formValues.DevelopmentMarketingName}"},
                {Constants.RegisterInterestForm.PropertiesTableUrl, propertiesLink},
                {Constants.RegisterInterestForm.PropertiesTableButtonLabel, development.ViewPropertiesButtonLabel},
                {Constants.RegisterInterestForm.BrandLogo, brandImage.Path},
                {Constants.RegisterInterestForm.BrandLogoAlt, brandImage.Alt},
                {Constants.RegisterInterestForm.AccessMyHomeLink, accessMyHomeLink},
                {Constants.RegisterInterestForm.DevelopmentAddress, developmentAddress},
                {Constants.RegisterInterestForm.OurVisionLogo, ourVisionImage},
                {Constants.RegisterInterestForm.DisclaimerHeader, disclaimerHeader},
                {Constants.RegisterInterestForm.Disclaimer, disclaimer},
                {Constants.RegisterInterestForm.AccessMyHomeImage, accessMyHomeImage},
                {Constants.RegisterInterestForm.MyHomeSignInImage, myHomeSignInImage},
                {Constants.RegisterInterestForm.TermsAndConditionsLink, termsAndConditionsLink},
                {Constants.RegisterInterestForm.PrivacyPolicyLink, privacyPolicyLink},
                {Constants.RegisterInterestForm.PropertyType, developmentPropertyType},
                {Constants.RegisterInterestForm.PropertyPrice, development.PriceRange},
                {Constants.RegisterInterestForm.MyHomeCreateAccountLink, myHomeCreateAccountLink},
                {Constants.RegisterInterestForm.SignInLink, signInLink},
                {Constants.RegisterInterestForm.UnsubscribeLink, unsubscribeLink},
                {Constants.RegisterInterestForm.OurVisionLink, ourVisionLink},
                {Constants.RegisterInterestForm.LogoLink, logoLink},
                {Constants.RegisterInterestForm.SearchAndAlertsImage, searchAndAlertsImage},
                {Constants.RegisterInterestForm.SavedPropertiesImage, savedPropertiesImage},
                {Constants.RegisterInterestForm.MortgageCalculatorImage, mortgageCalculatorImage},
                {Constants.RegisterInterestForm.ViewPropertiesButton, GetViewPropertiesButton(development.ViewPropertiesButtonLabel, propertiesLink)},
                {Constants.RegisterInterestForm.ViewDevelopment, developmentViewButtonLink},
                {
                    Constants.RegisterInterestForm.RegisterInterestLeftData,
                     $"{GetUserMemoDataFromRegisterInterestForm(formValues, emailTemplate)}"
                },
                {
                    Constants.RegisterInterestForm.ContactByEmailValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsEmail)
                },
                {
                    Constants.RegisterInterestForm.ContactByPhoneValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsPhone)
                },
                {
                    Constants.RegisterInterestForm.ContactByPostValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsPost)
                },
                {
                    Constants.RegisterInterestForm.ContactByTextValueToken,
                    MatchContactType(formValues.ContactTypeList, Constants.RegisterInterestForm.ContactTypeIsText)
                },
                {
                    Constants.EmailNotification.Tokens.MarketingTrackingTokenStatic,
                    marketingTrackingTokenStatic
                },
                {
                    Constants.EmailNotification.Tokens.MarketingTrackingTokenDynamic,
                    marketingTrackingTokenDynamic
                }
            };

            return bodyRichText.ReplaceKeywords(replacements);
        }

        #endregion Register Interest Public Methods

        #region Portfolio Request Public Methods

        public static PortfolioRequestModel GetPortfolioRequestSerializableModel(this PortfolioRequestFormValues portfolioRequestFormValues, Item userEmailMessageTemplateItem)
        {
            var model = new PortfolioRequestModel();
            var gdprPostOption = false;
            if (portfolioRequestFormValues == null)
            {
                return model;
            }
            model.ReferenceId = Constants.PortfolioRequestForm.NullValue;
            model.DevId = portfolioRequestFormValues.DynamicDevelopmentId;
            model.DocDate = DateTime.Now.ToString(Constants.PortfolioRequestForm.DateDocFormatter);
            model.Title = "";
            model.FirstName = portfolioRequestFormValues.FirstName;
            model.Lastname = portfolioRequestFormValues.Surname;
            model.Email = portfolioRequestFormValues.EmailAddress;
            model.Phone = string.IsNullOrWhiteSpace(portfolioRequestFormValues.PhoneNoMandatory) ? portfolioRequestFormValues.PhoneNoOpt : portfolioRequestFormValues.PhoneNoMandatory;
            model.Memo = GetUserMemoDataFromPortfolioRequestForm(portfolioRequestFormValues, userEmailMessageTemplateItem);

            if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.ContactTypeList))
            {
                model.GdprEmail = ContactTypeListContainsValue(Constants.GdprTypes.Email, portfolioRequestFormValues.ContactTypeList);
                model.GdprPhone = ContactTypeListContainsValue(Constants.GdprTypes.Phone, portfolioRequestFormValues.ContactTypeList);
                model.GdprText = ContactTypeListContainsValue(Constants.GdprTypes.Text, portfolioRequestFormValues.ContactTypeList);
                model.GdprPost = ContactTypeListContainsValue(Constants.GdprTypes.Post, portfolioRequestFormValues.ContactTypeList);

                if (ContactTypeListContainsValue(Constants.GdprTypes.Post, portfolioRequestFormValues.ContactTypeList))
                {
                    gdprPostOption = true;
                }
            }
            else
            {
                model.GdprEmail = false;
                model.GdprPhone = false;
                model.GdprText = false;
                model.GdprPost = false;
            }

            // Check if User has requested a portfolio or opted may be contacted by post in GDPR
            // Business has agreed to update the contact address if it was provided by the user.
            if (gdprPostOption || !string.IsNullOrWhiteSpace(portfolioRequestFormValues.FirstAddressLine))
            {
                model.FirstAddressLine = portfolioRequestFormValues.FirstAddressLine;
                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.Town))
                    model.TownCity = portfolioRequestFormValues.Town;
                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.Postcode))
                    model.Postcode = portfolioRequestFormValues.Postcode;
                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.Countries))
                    model.Country = portfolioRequestFormValues.Countries;
                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.SecondAddressLine))
                    model.SecondAddressLine = portfolioRequestFormValues.SecondAddressLine;
                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.County))
                    model.County = portfolioRequestFormValues.County;
            }

            model.TrackTag = portfolioRequestFormValues.TrackingDetails;
            model.GdprpPptcDate = model.DocDate;
            model.GAClientID = portfolioRequestFormValues.GAClientID;

            return model;
        }

        public static EmailMessage GetPortfolioRequestEmailDataModel(PortfolioRequestFormValues formValues)
        {
            var emailTemplatePath = Sitecore.Configuration.Settings.GetSetting(Constants.PortfolioRequestForm.PortfolioRequestEmailTemplateSetting);
            var emailMessageTemplateItem = ItemExtensions.GetItemByPath(emailTemplatePath, false);

            var bodyRichTextHtmlValue = emailMessageTemplateItem[Templates.PortfolioRequestFormEmailTemplate.Fields.BodyRichText];
            var emailTemplateSubjectValue = emailMessageTemplateItem[Templates.PortfolioRequestFormEmailTemplate.Fields.Subject];
            var emailTemplateFromValue = emailMessageTemplateItem[Templates.PortfolioRequestFormEmailTemplate.Fields.From];
            var emailBodyText = emailMessageTemplateItem[Templates.PortfolioRequestFormEmailTemplate.Fields.BodyText];
            var emailTo = emailMessageTemplateItem[Templates.PortfolioRequestFormEmailTemplate.Fields.To];
            var emailBcc = emailMessageTemplateItem[Templates.PortfolioRequestFormEmailTemplate.Fields.BCC];
            var defaultEmailTo = emailMessageTemplateItem[Templates.PortfolioRequestFormEmailTemplate.Fields.DefaultEmailTo];

            if (string.IsNullOrWhiteSpace(emailTo) && !string.IsNullOrWhiteSpace(defaultEmailTo))
            {
                emailTo = defaultEmailTo;
            }

            var bodyRichText = string.Empty;

            if (!string.IsNullOrWhiteSpace(bodyRichTextHtmlValue))
            {
                bodyRichText = BuildPortfolioRequestEmailHtmlBody(formValues, bodyRichTextHtmlValue, emailMessageTemplateItem);
            }

            if (string.IsNullOrWhiteSpace(emailTo) && !string.IsNullOrWhiteSpace(emailBcc))
            {
                emailTo = emailBcc;
            }

            return new EmailMessage()
            {
                Subject = emailTemplateSubjectValue,
                From = emailTemplateFromValue,
                To = emailTo,
                BodyRichText = bodyRichText,
                BodyText = emailBodyText,
                BCC = emailBcc
            };
        }

        private static string BuildPortfolioRequestEmailHtmlBody(PortfolioRequestFormValues formValues, string bodyRichText, Item emailTemplate)
        {
            var noTrackingDetails = emailTemplate[Templates.PortfolioRequestFormEmailTemplate.Fields.NoTrackingDetails];

            var replacements = new Dictionary<string, string>
            {
                {Constants.PortfolioRequestForm.Placeholders.FirstName, formValues.FirstName},
                {Constants.PortfolioRequestForm.Placeholders.LastName, formValues.Surname},
                {Constants.PortfolioRequestForm.Placeholders.FirstAddressLine, AddressFormatter(formValues.FirstAddressLine)},
                {Constants.PortfolioRequestForm.Placeholders.SecondAddressLine, AddressFormatter(formValues.SecondAddressLine)},
                {Constants.PortfolioRequestForm.Placeholders.Town, AddressFormatter(formValues.Town)},
                {Constants.PortfolioRequestForm.Placeholders.County, AddressFormatter(formValues.County)},
                {Constants.PortfolioRequestForm.Placeholders.Postcode, AddressFormatter(formValues.Postcode)},
                {Constants.PortfolioRequestForm.Placeholders.Country, AddressFormatter(formValues.Countries, true)},
                {Constants.PortfolioRequestForm.Placeholders.PortfolioType, formValues.PortfolioType == Constants.PortfolioRequestForm.Types.PDF ?
                                                                                                            Constants.PortfolioRequestForm.TypesDescription.PDF
                                                                                                            : Constants.PortfolioRequestForm.TypesDescription.Post},
                {Constants.PortfolioRequestForm.Placeholders.EmailAddress, formValues.EmailAddress},
                {Constants.PortfolioRequestForm.Placeholders.CustomerPhoneNumber, string.IsNullOrWhiteSpace(formValues.PhoneNoMandatory) ? formValues.PhoneNoOpt : formValues.PhoneNoMandatory},
                {Constants.PortfolioRequestForm.Placeholders.ContactByEmailValue, MatchContactType(formValues.ContactTypeList, Constants.PortfolioRequestForm.ContactTypeIsEmail)},
                {Constants.PortfolioRequestForm.Placeholders.ContactByPhoneValue, MatchContactType(formValues.ContactTypeList, Constants.PortfolioRequestForm.ContactTypeIsPhone)},
                {Constants.PortfolioRequestForm.Placeholders.ContactByPostValue, MatchContactType(formValues.ContactTypeList, Constants.PortfolioRequestForm.ContactTypeIsPost)},
                {Constants.PortfolioRequestForm.Placeholders.ContactByTextValue, MatchContactType(formValues.ContactTypeList, Constants.PortfolioRequestForm.ContactTypeIsText)},
                {
                    Constants.PortfolioRequestForm.Placeholders.TrackingDetailsToken,
                    !string.IsNullOrWhiteSpace(formValues.TrackingDetails) ? formValues.TrackingDetails : noTrackingDetails
                }
            };

            return bodyRichText.ReplaceKeywords(replacements);
        }

        public static EmailUserMessage GetPortfolioRequestEmailUserDataModel(PortfolioRequestFormValues formValues, Item emailMessageTemplateItem, FormSubmitContext formSubmitContext)
        {
            var bodyRichTextHtmlValue = emailMessageTemplateItem[Templates.PortfolioRequestUserFormEmailTemplate.Fields.BodyRichText];
            var emailTemplateSubjectValue = emailMessageTemplateItem[Templates.PortfolioRequestUserFormEmailTemplate.Fields.Subject];
            var emailTemplateFromValue = emailMessageTemplateItem[Templates.PortfolioRequestUserFormEmailTemplate.Fields.From];
            var emailBodyText = emailMessageTemplateItem[Templates.PortfolioRequestUserFormEmailTemplate.Fields.BodyText];
            var emailBCC = emailMessageTemplateItem[Templates.PortfolioRequestUserFormEmailTemplate.Fields.BCC];
            var sendEmailToUser = ((CheckboxField)emailMessageTemplateItem?.Fields[Templates.PortfolioRequestUserFormEmailTemplate.Fields.SendingMailToUser]).Checked;

            var bodyRichText = string.Empty;
            if (!string.IsNullOrWhiteSpace(bodyRichTextHtmlValue))
            {
                bodyRichText = BuildPortfolioRequestEmailUserHtmlBody(formValues, bodyRichTextHtmlValue, emailMessageTemplateItem, formSubmitContext);
            }

            var messageModel = new EmailUserMessage()
            {
                Subject = emailTemplateSubjectValue,
                From = emailTemplateFromValue,
                To = formValues.EmailAddress,
                BodyRichText = bodyRichText,
                BodyText = emailBodyText,
                BCC = emailBCC,
                SendingMailToUser = !string.IsNullOrEmpty(bodyRichText) && sendEmailToUser
            };

            return messageModel;
        }

        private static string BuildPortfolioRequestEmailUserHtmlBody(PortfolioRequestFormValues formValues, string bodyRichText, Item emailTemplate, FormSubmitContext formSubmitContext)
        {
            var developmentsService = GetDevelopmentsService();

            var currentItem = Context.Database.GetItem(formValues.Item.ID);
            if (currentItem == null)
            {
                return string.Empty;
            }

            var fullUrl = Sitecore.Web.WebUtil.GetFullUrl(String.Empty);
            var mediaItemExtensions = GetMediaItemExtensions();

            var privacyPolicyLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.PortfolioRequestUserFormEmailTemplate.Fields.PrivacyPolicyLink)}";
            var termsAndConditionsLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.PortfolioRequestUserFormEmailTemplate.Fields.TermsAndConditionsLink)}";
            var signInLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.PortfolioRequestUserFormEmailTemplate.Fields.SignInLink)}";
            var unsubscribeLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.PortfolioRequestUserFormEmailTemplate.Fields.UnsubscribeLink)}";
            var ourVisionImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.PortfolioRequestUserFormEmailTemplate.Fields.OurVisionImage);
            var ourVisionLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.PortfolioRequestUserFormEmailTemplate.Fields.OurVisionLink)}";

            var myHomeSignInImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.PortfolioRequestUserFormEmailTemplate.Fields.MyHomeSignInImage);
            var myHomeCreateAccountLink = $"{fullUrl}{emailTemplate.LinkFieldUrl(Templates.PortfolioRequestUserFormEmailTemplate.Fields.MyHomeCreateAccountLink)}";

            var searchAndAlertsImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.PortfolioRequestUserFormEmailTemplate.Fields.SearchAndAlertsImage);
            var savedPropertiesImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.PortfolioRequestUserFormEmailTemplate.Fields.SavedPropertiesImage);
            var mortgageCalculatorImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.PortfolioRequestUserFormEmailTemplate.Fields.MortgageCalculatorImage);

            var accessMyHomeImage = mediaItemExtensions.GetImageUrl(emailTemplate, Templates.PortfolioRequestUserFormEmailTemplate.Fields.AccessMyHomeImage);
            var uLinkFieldUrl = emailTemplate.LinkFieldUrl(Templates.PortfolioRequestUserFormEmailTemplate.Fields.PortfolioMagazinePDFLink);

            var portfolioMagazinePDFLink = $"{emailTemplate.LinkFieldUrl(Templates.PortfolioRequestUserFormEmailTemplate.Fields.PortfolioMagazinePDFLink)}";

            var disclaimerItem = Context.Database.GetItem(Templates.Disclaimer.ID);
            var disclaimerHeader = disclaimerItem[Templates.Disclaimer.Fields.DisclaimerHeader];
            var disclaimer = disclaimerItem[Templates.Disclaimer.Fields.GenericHTML];

            var logoLink = emailTemplate.Fields[Templates.PortfolioRequestUserFormEmailTemplate.Fields.GroupWebsiteUrl]?.Value;

            string thankYou;
            string delivery;
            string deliveryAddressRow;
            string electronicDownloadRow;
            string tableRow = emailTemplate.Fields[Templates.PortfolioRequestUserFormEmailTemplate.Fields.TableRowHtml]?.Value;

            if (formValues.PortfolioType == Constants.PortfolioRequestForm.Types.PDF)
            {
                thankYou = emailTemplate.Fields[Templates.PortfolioRequestUserFormEmailTemplate.Fields.ThankYouHtmlElectronic]?.Value;
                delivery = electronicDownloadRow = deliveryAddressRow = string.Empty;
            }
            else
            {
                thankYou = emailTemplate.Fields[Templates.PortfolioRequestUserFormEmailTemplate.Fields.ThankYouHtmlPhysical]?.Value;
                delivery = emailTemplate.Fields[Templates.PortfolioRequestUserFormEmailTemplate.Fields.DeliveryMethodHtmlPhysical]?.Value;
                deliveryAddressRow = FormatTableRow(emailTemplate.Fields[Templates.PortfolioRequestUserFormEmailTemplate.Fields.DeliveryAddressHtml]?.Value, tableRow);
                electronicDownloadRow = FormatTableRow(emailTemplate.Fields[Templates.PortfolioRequestUserFormEmailTemplate.Fields.ElectronicDownloadHtml]?.Value, tableRow);
            }

            var thankYouRow = string.Empty;
            var deliveryRow = string.Empty;

            if (!string.IsNullOrEmpty(thankYou))
            {
                thankYouRow = FormatTableRow(thankYou, tableRow);
            }

            if (!string.IsNullOrEmpty(delivery))
            {
                deliveryRow = FormatTableRow(delivery, tableRow);
            }

            var deliveryAddress = new StringBuilder();

            var br = "<br>";
            if (!string.IsNullOrWhiteSpace(formValues.FirstAddressLine))
            {
                deliveryAddress.Append($"{formValues.FirstAddressLine}{br}");
                if (!string.IsNullOrWhiteSpace(formValues.SecondAddressLine))
                {
                    deliveryAddress.Append($"{formValues.SecondAddressLine}{br}");
                }

                if (!string.IsNullOrWhiteSpace(formValues.Town))
                {
                    deliveryAddress.Append($"{formValues.Town}{br}");
                }

                if (!string.IsNullOrWhiteSpace(formValues.County))
                {
                    deliveryAddress.Append($"{formValues.County}{br}");
                }

                if (!string.IsNullOrWhiteSpace(formValues.Postcode))
                {
                    deliveryAddress.Append($"{formValues.Postcode}{br}");
                }

                if (!string.IsNullOrWhiteSpace(formValues.Countries))
                {
                    deliveryAddress.Append($"{formValues.Countries}{br}");
                }
            }

            var marketingTrackingValue = developmentsService.GetMarketingTrackingData(formSubmitContext);
            var marketingTrackingTokenStatic = '?' + marketingTrackingValue;
            var marketingTrackingTokenDynamic = '&' + marketingTrackingValue;

            var replacements = new Dictionary<string, string> {
                {Constants.PortfolioRequestForm.Placeholders.FirstName, formValues.FirstName},
                {Constants.PortfolioRequestForm.Placeholders.LastName,  formValues.Surname},
                {Constants.PortfolioRequestForm.Placeholders.ThankYouRow, thankYouRow},
                {Constants.PortfolioRequestForm.Placeholders.DeliveryRow, deliveryRow},
                {Constants.PortfolioRequestForm.Placeholders.DeliveryAddressRow, deliveryAddressRow},
                {Constants.PortfolioRequestForm.Placeholders.ElectronicDownloadRow, electronicDownloadRow},
                {Constants.PortfolioRequestForm.Placeholders.DeliveryAddress, deliveryAddress.ToString() },
                {Constants.PortfolioRequestForm.Placeholders.ContactByEmailValue, MatchContactType(formValues.ContactTypeList, Constants.PortfolioRequestForm.ContactTypeIsEmail)},
                {Constants.PortfolioRequestForm.Placeholders.ContactByPhoneValue, MatchContactType(formValues.ContactTypeList, Constants.PortfolioRequestForm.ContactTypeIsPhone)},
                {Constants.PortfolioRequestForm.Placeholders.ContactByPostValue, MatchContactType(formValues.ContactTypeList, Constants.PortfolioRequestForm.ContactTypeIsPost)},
                {Constants.PortfolioRequestForm.Placeholders.ContactByTextValue, MatchContactType(formValues.ContactTypeList, Constants.PortfolioRequestForm.ContactTypeIsText)},
                {Constants.PortfolioRequestForm.Placeholders.PrivacyPolicyLink, privacyPolicyLink},
                {Constants.PortfolioRequestForm.Placeholders.TermsAndConditionsLink, termsAndConditionsLink},
                {Constants.PortfolioRequestForm.Placeholders.SignInLink, signInLink},
                {Constants.PortfolioRequestForm.Placeholders.UnsubscribeLink, unsubscribeLink},
                {Constants.PortfolioRequestForm.Placeholders.PortfolioMagazinePDFLink, portfolioMagazinePDFLink},
                {Constants.PortfolioRequestForm.Placeholders.PortfolioMagazinePDFLinkText, DictionaryHelper.Dictionary("PortfolioRequestForm/PortfolioMagazinePDFLinkText", "Download your copy")},
                {Constants.PortfolioRequestForm.Placeholders.DisclaimerHeader, disclaimerHeader},
                {Constants.PortfolioRequestForm.Placeholders.Disclaimer, disclaimer},
                {Constants.PortfolioRequestForm.Placeholders.OurVisionLink, ourVisionLink},
                {Constants.PortfolioRequestForm.Placeholders.OurVisionLogo, ourVisionImage},
                {Constants.PortfolioRequestForm.Placeholders.AccessMyHomeImage, accessMyHomeImage},
                {Constants.PortfolioRequestForm.Placeholders.LogoLink, logoLink},
                {Constants.PortfolioRequestForm.Placeholders.MyHomeSignInImage, myHomeSignInImage},
                {Constants.PortfolioRequestForm.Placeholders.MyHomeCreateAccountLink, myHomeCreateAccountLink},
                {Constants.PortfolioRequestForm.Placeholders.SearchAndAlertsImage, searchAndAlertsImage},
                {Constants.PortfolioRequestForm.Placeholders.SavedPropertiesImage, savedPropertiesImage},
                {Constants.PortfolioRequestForm.Placeholders.MortgageCalculatorImage, mortgageCalculatorImage},
                {
                    Constants.EmailNotification.Tokens.MarketingTrackingTokenStatic,
                    marketingTrackingTokenStatic
                },
                {
                    Constants.EmailNotification.Tokens.MarketingTrackingTokenDynamic,
                    marketingTrackingTokenDynamic
                }
            };

            return bodyRichText.ReplaceKeywords(replacements);
        }

        #endregion Portfolio Request Public Methods

        #region Development Name Public Methods

        public static string GetDevelopmentMarketingName()
        {
            var currentPage = GetCurrentPage();
            if (currentPage.Template.ID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                return GetDevelopmentMarketingName(currentPage);
            }
            else if (currentPage.Template.ID.Equals(Templates.Pages.PhasePage.ID))
            {
                return GetDevelopmentMarketingName(currentPage.Parent);
            }
            else if (currentPage.Template.ID.Equals(Templates.Pages.PropertyPage.ID))
            {
                if (QueryStringsHelper.QueryStringContainsKey(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId))
                {
                    return GetDevelopmentMarketingNameForPropertyPage(QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId));
                }
            }
            return string.Empty;
        }

        private static string GetDevelopmentMarketingName(Item developmentItem)
        {
            var developmentDynamicImportedDevelopment =
                developmentItem.Fields[Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment]?.Value;

            ID.TryParse(developmentDynamicImportedDevelopment, out var dynamicsDevelopmentId);

            var importedDevelopment = !ID.IsNullOrEmpty(dynamicsDevelopmentId)
                ? ItemExtensions.GetItemById(dynamicsDevelopmentId)
                : null;

            return importedDevelopment != null
                ? importedDevelopment.Fields[Templates.DynamicsData.Development.Fields.DevelopmentMarketingName]?.Value : string.Empty;
        }

        private static Item GetCurrentPage()
        {
            var currentPage = Context.Item;
            var contextItemIdStr = HttpContext.Current.Request.Params[Foundation.Forms.Constants.SetParametersConstants.ContextItem];
            if (currentPage == null && !string.IsNullOrEmpty(contextItemIdStr))
            {
                currentPage = Context.Site.Database.GetItem(new ShortID(contextItemIdStr).ToID());
            }
            return currentPage;
        }

        private static string GetDevelopmentMarketingNameForPropertyPage(string developmentShortId)
        {
            if (string.IsNullOrWhiteSpace(developmentShortId))
            {
                return string.Empty;
            }

            var developmentId = GetNormalId(developmentShortId);

            var development = !ID.IsNullOrEmpty(developmentId) ? ItemExtensions.GetItemById(developmentId) : null;

            return development != null ? GetDevelopmentMarketingName(development) : string.Empty;
        }

        private static ID GetNormalId(string shortIdValue)
        {
            if (!string.IsNullOrWhiteSpace(shortIdValue) && ShortID.TryParse(shortIdValue, out var shortId))
            {
                return shortId.ToID();
            }

            return null;
        }

        #endregion

        #region Private Methods

        private static string GetMemoDataFromRegisterInterestForm(RegisterInterestFormValues registerInterestFomValues)
        {
            var memo = new StringBuilder();
            var dictionaryExtension = GetDictionaryService();

            GetDevelopmentPhasePlot(registerInterestFomValues, memo, dictionaryExtension);
            GetRequestViewingData(registerInterestFomValues, memo, dictionaryExtension);
            GetCallBackData(registerInterestFomValues, memo, dictionaryExtension);
            GetRequestBrochureData(registerInterestFomValues, memo, dictionaryExtension);
            return memo.ToString();
        }

        private static string GetMemoDataFromLandingForm(LandingFormValues landingFomValues, Item userEmailMessageTemplateItem)
        {

            if (userEmailMessageTemplateItem != null)
            {
                CheckboxField summaryCommentDefault = userEmailMessageTemplateItem.Fields[Templates.UserEmailTemplate.Fields.SummaryCommentDefault];

                if (summaryCommentDefault.Checked && !string.IsNullOrWhiteSpace(userEmailMessageTemplateItem[Templates.UserEmailTemplate.Fields.SummaryCommentDefaultText]))
                {
                    return userEmailMessageTemplateItem[Templates.UserEmailTemplate.Fields.SummaryCommentDefaultText];
                }
            }

            var memo = new StringBuilder();
            var dictionaryExtension = GetDictionaryService();

            GetDevelopmentPhasePlot(landingFomValues, memo, dictionaryExtension);
            GetRequestViewingData(landingFomValues, memo, dictionaryExtension);
            GetCallBackData(landingFomValues, memo, dictionaryExtension);
            GetRequestBrochureData(landingFomValues, memo, dictionaryExtension);

            return memo.ToString();
        }

        private static string GetUserMemoDataFromRegisterInterestForm(RegisterInterestFormValues registerInterestFomValues, Item emailTemplate)
        {
            var memo = new StringBuilder();
            GetUserRequestViewingData(registerInterestFomValues, memo, emailTemplate);
            GetUserRequestedCallBackData(registerInterestFomValues, memo, emailTemplate);
            GetUserRequestedBrochureData(registerInterestFomValues, memo, emailTemplate);
            GetUserReferredMailData(registerInterestFomValues, memo, emailTemplate);
            return memo.ToString();
        }

        private static string GetUserMemoDataFromLandingForm(LandingFormValues landingFomValues, Item emailTemplate)
        {
            var memo = new StringBuilder();
            GetUserRequestViewingData(landingFomValues, memo, emailTemplate);
            GetUserRequestedCallBackData(landingFomValues, memo, emailTemplate);
            GetUserRequestedBrochureData(landingFomValues, memo, emailTemplate);
            GetUserReferredMailData(landingFomValues, memo, emailTemplate);
            return memo.ToString();
        }

        private static string GetUserMemoDataFromPortfolioRequestForm(PortfolioRequestFormValues portfolioRequestFormValues, Item userEmailMessageTemplateItem)
        {
            string memoTitle = string.Empty;
            var memoTitleItem = userEmailMessageTemplateItem[Templates.PortfolioRequestUserFormEmailTemplate.Fields.MemoTitle];
            if (memoTitleItem != null)
            {
                memoTitle = $"{memoTitleItem} ";
            }
            var copyType = portfolioRequestFormValues.PortfolioType == Constants.PortfolioRequestForm.Types.PDF ? Constants.PortfolioRequestForm.Digital : Constants.PortfolioRequestForm.Printed;
            StringBuilder memo = new StringBuilder();
            memo.Append(memoTitle.Contains(Constants.PortfolioRequestForm.Placeholders.MemoTitlePortfolioType) ? memoTitle.Replace(Constants.PortfolioRequestForm.Placeholders.MemoTitlePortfolioType, copyType) : memoTitle);
            if (portfolioRequestFormValues.PortfolioType == Constants.PortfolioRequestForm.Types.Post)
            {
                var memoAddress = userEmailMessageTemplateItem[Templates.PortfolioRequestUserFormEmailTemplate.Fields.MemoAddress];
                var addressFirstLine = memoAddress.Contains(Constants.PortfolioRequestForm.Placeholders.MemoAddress) ? memoAddress.Replace(Constants.PortfolioRequestForm.Placeholders.MemoAddress, portfolioRequestFormValues.FirstAddressLine) : memoAddress;
                memo.AppendFormat(addressFirstLine);
                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.SecondAddressLine))
                {
                    memo.AppendFormat(" {0},", portfolioRequestFormValues.SecondAddressLine);
                }

                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.Town))
                {
                    memo.AppendFormat(" {0},", portfolioRequestFormValues.Town);
                }

                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.County))
                {
                    memo.AppendFormat(" {0},", portfolioRequestFormValues.County);
                }
                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.Postcode))
                {
                    memo.AppendFormat(" {0},", portfolioRequestFormValues.Postcode);
                }
                if (!string.IsNullOrWhiteSpace(portfolioRequestFormValues.Countries))
                {
                    memo.AppendFormat(" {0}.", portfolioRequestFormValues.Countries);
                }
            }
            return memo.ToString();
        }

        private static void GetDevelopmentPhasePlot(RegisterInterestFormValues registerInterestFomValues, StringBuilder memo, IDictionaryExtensions dictionaryExtension)
        {
            var devPhasePlot = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(registerInterestFomValues.DevelopmentMarketingName))
            {
                devPhasePlot.Append(registerInterestFomValues.DevelopmentMarketingName);
            }
            if (!string.IsNullOrWhiteSpace(registerInterestFomValues.PhaseMarketingName))
            {
                devPhasePlot.Append(", ").Append(registerInterestFomValues.PhaseMarketingName);
            }
            if (!string.IsNullOrWhiteSpace(registerInterestFomValues.PropertyPlotCode))
            {
                devPhasePlot.Append(", ").Append(registerInterestFomValues.PropertyPlotCode);
            }

            if (!string.IsNullOrWhiteSpace(devPhasePlot.ToString()))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/DevelopmentPhaseProperty",
                    "This person registered for {0}."), devPhasePlot.ToString());
            }
        }

        private static void GetDevelopmentPhasePlot(LandingFormValues landingFomValues, StringBuilder memo, IDictionaryExtensions dictionaryExtension)
        {
            var devPhasePlot = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(landingFomValues.DevelopmentMarketingName))
            {
                devPhasePlot.Append(landingFomValues.DevelopmentMarketingName);
            }
            if (!string.IsNullOrWhiteSpace(landingFomValues.PhaseMarketingName))
            {
                devPhasePlot.Append(", ").Append(landingFomValues.PhaseMarketingName);
            }
            if (!string.IsNullOrWhiteSpace(landingFomValues.PropertyPlotCode))
            {
                devPhasePlot.Append(", ").Append(landingFomValues.PropertyPlotCode);
            }

            if (!string.IsNullOrWhiteSpace(devPhasePlot.ToString()))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/DevelopmentPhaseProperty",
                    "This person registered for {0}."), devPhasePlot.ToString());
            }
        }

        private static void GetRequestBrochureData(RegisterInterestFormValues registerInterestFomValues, StringBuilder memo, IDictionaryExtensions dictionaryExtension)
        {
            if (registerInterestFomValues.CheckboxRequestBrochure)
            {
                memo.Append(dictionaryExtension.Dictionary("/RegisterInterestForm/RequestBrochure",
                    " This person would like to receive a brochure."));
            }
            if (registerInterestFomValues.CheckboxRequestBrochure && !string.IsNullOrWhiteSpace(registerInterestFomValues.Brochure))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/SelectedBrochure",
                    " The selected brochure are: {0}."), registerInterestFomValues.Brochure);
            }
        }

        private static void GetRequestBrochureData(LandingFormValues landingFormValues, StringBuilder memo, IDictionaryExtensions dictionaryExtension)
        {
            if (landingFormValues.CheckboxRequestBrochure)
            {
                memo.Append(dictionaryExtension.Dictionary("/RegisterInterestForm/RequestBrochure",
                    " This person would like to receive a brochure."));
            }
            if (landingFormValues.CheckboxRequestBrochure && !string.IsNullOrWhiteSpace(landingFormValues.Brochure))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/SelectedBrochure",
                    " The selected brochure(s) are: {0}."), landingFormValues.Brochure);
            }
        }

        private static void GetCallBackData(RegisterInterestFormValues registerInterestFomValues, StringBuilder memo, IDictionaryExtensions dictionaryExtension)
        {
            if (registerInterestFomValues.CheckBoxCallBack)
            {
                memo.Append(dictionaryExtension.Dictionary("/RegisterInterestForm/RequestCall",
                    " This person would like to request a call."));
            }
            if (registerInterestFomValues.CheckBoxCallBack && !string.IsNullOrWhiteSpace(registerInterestFomValues.PhoneNoMandatory))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/ProvidedPhoneNumber",
                    " The provided call number is {0}."), registerInterestFomValues.PhoneNoMandatory);
            }
        }

        private static void GetCallBackData(LandingFormValues landingFomValues, StringBuilder memo, IDictionaryExtensions dictionaryExtension)
        {
            if (landingFomValues.CheckBoxCallBack)
            {
                memo.Append(dictionaryExtension.Dictionary("/RegisterInterestForm/RequestCall",
                    " This person would like to request a call."));
            }
            if (landingFomValues.CheckBoxCallBack && !string.IsNullOrWhiteSpace(landingFomValues.PhoneNoMandatory))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/ProvidedPhoneNumber",
                    " The provided call number is {0}."), landingFomValues.PhoneNoMandatory);
            }
        }

        private static void GetRequestViewingData(RegisterInterestFormValues registerInterestFomValues, StringBuilder memo, IDictionaryExtensions dictionaryExtension)
        {
            if (registerInterestFomValues.CheckboxRequestViewing)
            {
                memo.Append(dictionaryExtension.Dictionary("/RegisterInterestForm/RequestViewing",
                    " This person would like to arrange a viewing."));
            }
            if (!string.IsNullOrWhiteSpace(registerInterestFomValues.VisitType))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/RequestedVisitType",
                    " Preferred type of visit is: {0}."), registerInterestFomValues.VisitType);
            }
            if (registerInterestFomValues.CheckboxRequestViewing && !string.IsNullOrWhiteSpace(registerInterestFomValues.ArrangeViewingDate))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/DateChosen",
                    " The preferred date is {0}."), registerInterestFomValues.ArrangeViewingDate);
            }
            if (registerInterestFomValues.CheckboxRequestViewing && !string.IsNullOrWhiteSpace(registerInterestFomValues.CallbackTimeRadioButtons))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/PreferredTime",
                    " The preferred time is {0}."), registerInterestFomValues.CallbackTimeRadioButtons);
            }
        }

        private static void GetRequestViewingData(LandingFormValues landingFormValues, StringBuilder memo, IDictionaryExtensions dictionaryExtension)
        {
            if (landingFormValues.CheckboxRequestViewing)
            {
                memo.Append(dictionaryExtension.Dictionary("/RegisterInterestForm/RequestViewing",
                    " This person would like to arrange a viewing."));
            }
            if (!string.IsNullOrWhiteSpace(landingFormValues.VisitType))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/RequestedVisitType",
                    " Preferred type of visit is: {0}."), landingFormValues.VisitType);
            }
            if (landingFormValues.CheckboxRequestViewing && !string.IsNullOrWhiteSpace(landingFormValues.ArrangeViewingDate))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/DateChosen",
                    " The preferred date is {0}."), landingFormValues.ArrangeViewingDate);
            }
            if (landingFormValues.CheckboxRequestViewing && !string.IsNullOrWhiteSpace(landingFormValues.CallbackTimeRadioButtons))
            {
                memo.AppendFormat(dictionaryExtension.Dictionary("/RegisterInterestForm/PreferredTime",
                    " The preferred time is {0}."), landingFormValues.CallbackTimeRadioButtons);
            }
        }

        private static void GetUserRequestViewingData(RegisterInterestFormValues registerInterestFomValues, StringBuilder memo, Item emailTemplate)
        {
            var checkboxRequestViewing = registerInterestFomValues.CheckboxRequestViewing;
            var requestedArrangeTitle = emailTemplate[Templates.RegisterInterestUserFormEmailTemplate.Fields.RequestedArrangeTitle];
            var requestedArrangeTimeTitle = emailTemplate[Templates.RegisterInterestUserFormEmailTemplate.Fields.RequestedArrangeTimeTitle];

            if (checkboxRequestViewing && !string.IsNullOrWhiteSpace(requestedArrangeTitle))
            {
                memo.Append($"<strong>{requestedArrangeTitle} {GetVisitType(registerInterestFomValues.VisitType)} on</strong>");
                memo.Append("<ul>");
                memo.Append($"<li>{registerInterestFomValues.ArrangeViewingDate}</li>");
                if (!string.IsNullOrWhiteSpace(requestedArrangeTimeTitle) && !string.IsNullOrWhiteSpace(registerInterestFomValues.CallbackTimeRadioButtons))
                {
                    memo.Append($"<li>{requestedArrangeTimeTitle} {registerInterestFomValues.CallbackTimeRadioButtons}</li>");
                }
                memo.Append("</ul>");
                memo.Append("<br>");
                memo.Append("<br>");
            }
        }

        private static void GetUserRequestViewingData(LandingFormValues landingFormFomValues, StringBuilder memo, Item emailTemplate)
        {
            var checkboxRequestViewing = landingFormFomValues.CheckboxRequestViewing;
            var requestedArrangeTitle = emailTemplate[Templates.UserEmailTemplate.Fields.RequestedArrangeTitle];
            var requestedArrangeTimeTitle = emailTemplate[Templates.UserEmailTemplate.Fields.RequestedArrangeTimeTitle];

            if (checkboxRequestViewing && !string.IsNullOrWhiteSpace(requestedArrangeTitle))
            {
                if (!string.IsNullOrWhiteSpace(requestedArrangeTimeTitle) && !string.IsNullOrWhiteSpace(landingFormFomValues.CallbackTimeRadioButtons))
                {
                memo.Append($"<strong>{requestedArrangeTitle} {GetVisitType(landingFormFomValues.VisitType)} on</strong>");
                memo.Append("<ul>");
                memo.Append($"<li>{landingFormFomValues.ArrangeViewingDate}</li>");
                    memo.Append($"<li>{requestedArrangeTimeTitle} {landingFormFomValues.CallbackTimeRadioButtons}</li>");
                memo.Append("</ul>");
                memo.Append("<br>");
                }
                memo.Append("<br>");
            }
        }

        private static void GetUserRequestedCallBackData(RegisterInterestFormValues registerInterestFomValues, StringBuilder memo, Item emailTemplate)
        {
            var requestedCallBackTitle = emailTemplate[Templates.RegisterInterestUserFormEmailTemplate.Fields.RequestedCallBackTitle];
            var givenMobileTitle = emailTemplate[Templates.RegisterInterestUserFormEmailTemplate.Fields.GivenMobileTitle];

            if (registerInterestFomValues.CheckBoxCallBack && !string.IsNullOrWhiteSpace(requestedCallBackTitle) && !string.IsNullOrWhiteSpace(givenMobileTitle) )
            {
                memo.AppendLine($"<strong>{requestedCallBackTitle}</strong>:");
                memo.Append("<ul> <li>" + givenMobileTitle + ": " + registerInterestFomValues.PhoneNoMandatory + "</li></ul><br>");
            }
        }

        private static void GetUserRequestedCallBackData(LandingFormValues LandingFormFomValues, StringBuilder memo, Item emailTemplate)
        {
            var requestedCallBackTitle = emailTemplate[Templates.UserEmailTemplate.Fields.RequestedCallBackTitle];
            var givenMobileTitle = emailTemplate[Templates.UserEmailTemplate.Fields.GivenMobileTitle];
            var timeOfDayTitle = emailTemplate[Templates.UserEmailTemplate.Fields.TimeOfDayTitle];

            if (LandingFormFomValues.CheckBoxCallBack && !string.IsNullOrWhiteSpace(requestedCallBackTitle) && !string.IsNullOrWhiteSpace(givenMobileTitle) && !string.IsNullOrWhiteSpace(timeOfDayTitle))
            {
                memo.AppendLine($"<strong>{requestedCallBackTitle}</strong>:");
                memo.Append("<ul> <li>" + givenMobileTitle + ": " + LandingFormFomValues.PhoneNoMandatory + "</li> </ul><br>");
            }
        }

        private static void GetUserRequestedBrochureData(RegisterInterestFormValues registerInterestFomValues, StringBuilder memo, Item emailTemplate)
        {
            var requestedBrochureTitle = emailTemplate[Templates.RegisterInterestUserFormEmailTemplate.Fields.RequestedBrochureTitle];
            var brochureAddressTitle = emailTemplate[Templates.RegisterInterestUserFormEmailTemplate.Fields.BrochureAddressTitle];

            if (registerInterestFomValues.CheckboxRequestBrochure && !string.IsNullOrWhiteSpace(requestedBrochureTitle) && !string.IsNullOrWhiteSpace(brochureAddressTitle))
            {
                memo.Append($"<strong>{requestedBrochureTitle}</strong>:");
                memo.Append($"<ul>{string.Join(Environment.NewLine, registerInterestFomValues.Brochure.Split(',').Select(x => $"<li>{x}</li>"))}{Environment.NewLine}</ul>");
                if (!string.IsNullOrEmpty(registerInterestFomValues.BrochurePostcode))
                {
                    memo.Append(brochureAddressTitle + ":" + "<br>" + registerInterestFomValues.BrochurePostcode);
                }
                memo.Append("<br>");
                memo.Append("<br>");
            }
        }

        private static void GetUserRequestedBrochureData(LandingFormValues landingFormValues, StringBuilder memo, Item emailTemplate)
        {
            var requestedBrochureTitle = emailTemplate[Templates.UserEmailTemplate.Fields.RequestedBrochureTitle];
            var brochureAddressTitle = emailTemplate[Templates.UserEmailTemplate.Fields.BrochureAddressTitle];

            if (landingFormValues.CheckboxRequestBrochure && !string.IsNullOrWhiteSpace(requestedBrochureTitle) && !string.IsNullOrWhiteSpace(brochureAddressTitle))
            {
                memo.Append($"<strong>{requestedBrochureTitle}</strong>:");
                memo.Append($"<ul>{string.Join(Environment.NewLine, landingFormValues.Brochure.Split(',').Select(x => $"<li>{x}</li>"))}{Environment.NewLine}</ul>");
                if (!string.IsNullOrEmpty(landingFormValues.BrochurePostcode))
                {
                    memo.Append(brochureAddressTitle + ":" + "<br>" + landingFormValues.BrochurePostcode);
                }
                memo.Append("<br>");
                memo.Append("<br>");
            }
        }

        private static void GetUserReferredMailData(RegisterInterestFormValues registerInterestFomValues, StringBuilder memo, Item emailTemplate)
        {
            var referredMailTitle = emailTemplate[Templates.RegisterInterestUserFormEmailTemplate.Fields.ReferredMailTitle];

            if (!string.IsNullOrEmpty(registerInterestFomValues.RecommendFriendEmail) && !string.IsNullOrWhiteSpace(referredMailTitle))
            {
                memo.Append($"<strong>{referredMailTitle}</strong>:");
                memo.Append("<br>" + registerInterestFomValues.RecommendFriendEmail);
                memo.Append("<br>");
            }
        }

        private static void GetUserReferredMailData(LandingFormValues landingFomValues, StringBuilder memo, Item emailTemplate)
        {
            var referredMailTitle = emailTemplate[Templates.UserEmailTemplate.Fields.ReferredMailTitle];

            if (!string.IsNullOrEmpty(landingFomValues.RecommendFriendEmail) && !string.IsNullOrWhiteSpace(referredMailTitle))
            {
                memo.Append($"<strong>{referredMailTitle}</strong>:");
                memo.Append("<br>" + landingFomValues.RecommendFriendEmail);
                memo.Append("<br>");
            }
        }

        private static IDictionaryExtensions GetDictionaryService()
        {
            return DependencyResolver.Current.GetService<IDictionaryExtensions>();
        }

        private static IDevelopmentsService GetDevelopmentsService()
        {
            return DependencyResolver.Current.GetService<IDevelopmentsService>();
        }

        private static IMediaItemExtensions GetMediaItemExtensions()
        {
            return DependencyResolver.Current.GetService<IMediaItemExtensions>();
        }

        private static IDevelopmentsRepository GetDevelopmentsRepository()
        {
            return DependencyResolver.Current.GetService<IDevelopmentsRepository>();
        }

        private static Item GetDevelopmentItem(Item currentItem)
        {
            if (currentItem.TemplateID == Templates.Pages.PropertyPage.ID)
            {
                var developmentShortId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
                if (!string.IsNullOrWhiteSpace(developmentShortId) && ShortID.TryParse(developmentShortId, out var devShortId))
                {
                    var developmentPageId = devShortId.ToID();
                    return Context.Database.GetItem(developmentPageId);
                }
            }
            else if (currentItem.TemplateID == Templates.Pages.PhasePage.ID || currentItem.TemplateID == Templates.Pages.DevelopmentLandingPage.ID)
            {
                return currentItem.Parent;
            }
            return currentItem;
        }

        private static string GetDevelopmentNameForThankYouMessage(Item currentItem, string phasename, string developmentName)
        {
            var itemType = CheckItemType(currentItem);
            if (itemType.Equals(Constants.RegisterInterestForm.PhaseItemType))
            {
                return $"{phasename}, {developmentName},";
            }
            else if (itemType.Equals(Constants.RegisterInterestForm.PropertyItemType))
            {
                return $"the property of {developmentName},";
            }

            return $"{developmentName},";
        }

        private static string CheckItemType(Item item)
        {
            if (item.TemplateID == Templates.Pages.PropertyPage.ID)
            {
                return Constants.RegisterInterestForm.PropertyItemType;
            }
            else if (item.TemplateID == Templates.Pages.PhasePage.ID)
            {
                return Constants.RegisterInterestForm.PhaseItemType;
            }
            else if (item.TemplateID == Templates.Pages.DevelopmentLandingPage.ID)
            {
                return Constants.RegisterInterestForm.LandingPageItemType;
            }

            return Constants.RegisterInterestForm.DevelopmentItemType;
        }

        private static string MatchContactType(string contactValues, string constValueToMatch)
        {
            if (string.IsNullOrWhiteSpace(contactValues))
            {
                return Constants.ContactTypeNo;
            }

            var isContactTypeSelected = GetContactTypesPairingValues(contactValues, constValueToMatch);

            return isContactTypeSelected ? Constants.ContactTypeYes : Constants.ContactTypeNo;
        }

        private static bool GetContactTypesPairingValues(string contactValues, string constValueToMatch)
        {
            var contactTypes = contactValues.Split(',');

            return contactTypes.Any() && contactTypes.Any(type => constValueToMatch.Contains(type.ToLower().Trim()));
        }

        private static string GetViewPropertiesButton(string viewPropertiesButtonLabel, string propertiesTableUrl)
        {
            var memo = new StringBuilder();
            if (!String.IsNullOrEmpty(viewPropertiesButtonLabel))
            {
                memo.AppendLine("<td align='center' valign='center' style='border-radius: 4px; background-color: #0050c1; width: 130px; height: 40px;'>");
                memo.Append($"<a rel='noopener noreferrer' href='{propertiesTableUrl}' target='_blank' style='border-radius: 4px; color: #ffffff; display: inline-block; font-family: Arial, Helvetica, sans-serif; font-size: 13px; font-weight: bold; padding: 13px 8px; line-height: 20px; text-align: center; text-decoration: none;'>");
                memo.Append($"{viewPropertiesButtonLabel}");
                memo.AppendLine("</a>");
                memo.Append("</td>");
                memo.AppendLine("<td align='center' valign='center' style='background-color: #ffffff; width: 20px; height: 40px;'>&nbsp;</td>");
            }
            else
            {
                memo.Append(String.Empty);
            }
            return memo.ToString();
        }

        private static string GetVisitType(string visitType)
        {
            if (visitType.ToLower().Contains(Constants.VisitType.Site))
            {
                return Constants.VisitType.SiteTour;
            }

            else
            {
                return Constants.VisitType.VirtualTour;
            }
        }

        public static string GetImageUrl(Item currentItem, ID itemId)
        {
            if (currentItem != null)
            {
                ImageField image = currentItem.Fields[itemId];

                if (image?.MediaItem != null)
                {
                    return MediaItemHelper.GetMediaUrl(image.MediaItem);
                }
            }

            return string.Empty;
        }

        private static string FormatTableRow(string value, string htmlTemplate)
        {
            if (htmlTemplate != null && value != null)
            {
                return htmlTemplate.Replace(Constants.PortfolioRequestForm.Placeholders.TableRowContent, value);
            }
            else
            {
                return string.Empty;
            }
        }

        private static bool ContactTypeListContainsValue(string value, string contactTypeList)
        {
            return contactTypeList.ToLower().Contains(value);
        }

        private static string AddressFormatter(string value, bool isCountry = false)
        {
            var result = string.Empty;
            if (!string.IsNullOrEmpty(value))
            {
                result = $"{value}{(!isCountry ? ", " : ".")}";
            }
            return result;
        }

        private static void GetRegisterInterestRequestAddressData(RegisterInterestFormValues registerInterestFormValues, StringBuilder memo)
        {
            memo.AppendFormat(" {0},", registerInterestFormValues.FirstAddressLine);
            if (!string.IsNullOrWhiteSpace(registerInterestFormValues.SecondAddressLine))
            {
                memo.AppendFormat(" {0},", registerInterestFormValues.SecondAddressLine);
            }

            if (!string.IsNullOrWhiteSpace(registerInterestFormValues.Town))
            {
                memo.AppendFormat(" {0},", registerInterestFormValues.Town);
            }

            if (!string.IsNullOrWhiteSpace(registerInterestFormValues.County))
            {
                memo.AppendFormat(" {0},", registerInterestFormValues.County);
            }
            if (!string.IsNullOrWhiteSpace(registerInterestFormValues.Postcode))
            {
                memo.AppendFormat(" {0},", registerInterestFormValues.Postcode);
            }
            if (!string.IsNullOrWhiteSpace(registerInterestFormValues.Countries))
            {
                memo.AppendFormat(" {0}.", registerInterestFormValues.Countries);
            }
        }

        private static void GetLandingFormAddressData(LandingFormValues landingFormValues, StringBuilder memo)
        {
            memo.AppendFormat(" {0},", landingFormValues.FirstAddressLine);
            if (!string.IsNullOrWhiteSpace(landingFormValues.SecondAddressLine))
            {
                memo.AppendFormat(" {0},", landingFormValues.SecondAddressLine);
            }

            if (!string.IsNullOrWhiteSpace(landingFormValues.Town))
            {
                memo.AppendFormat(" {0},", landingFormValues.Town);
            }

            if (!string.IsNullOrWhiteSpace(landingFormValues.County))
            {
                memo.AppendFormat(" {0},", landingFormValues.County);
            }
            if (!string.IsNullOrWhiteSpace(landingFormValues.Postcode))
            {
                memo.AppendFormat(" {0},", landingFormValues.Postcode);
            }
            if (!string.IsNullOrWhiteSpace(landingFormValues.Countries))
            {
                memo.AppendFormat(" {0}.", landingFormValues.Countries);
            }
        }

        #endregion
    }
}