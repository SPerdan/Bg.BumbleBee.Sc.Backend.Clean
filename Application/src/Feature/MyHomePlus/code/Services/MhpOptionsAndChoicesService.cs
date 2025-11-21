using BG.Feature.MyHomePlus.Models.OptionsAndChoices;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using Sitecore.Configuration;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpOptionsAndChoicesService : IMhpOptionsAndChoicesService
    {
        private readonly IMhpRepository _mhpRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly IAdminPlusOptionsAndChoicesService _adminPlusOptionsAndChoicesService;
        private readonly IMhpDevelopmentService _mhpDevelopmentService;

        private static readonly string OptionsAndChoicesApiPath = Settings.GetSetting(Constants.OptionsAndChoices.OptionsAndChoicesApiPath);
        private static readonly string OptionsApiPath = Settings.GetSetting(Constants.OptionsAndChoices.OptionApiPath);

        public MhpOptionsAndChoicesService(IMhpRepository mhpRepository, IDictionaryExtensions dictionaryExtensions,
            IAdminPlusOptionsAndChoicesService adminPlusOptionsAndChoicesService, IMhpDevelopmentService mhpDevelopmentService)
        {
            _mhpRepository = mhpRepository;
            _dictionaryExtensions = dictionaryExtensions;
            _adminPlusOptionsAndChoicesService = adminPlusOptionsAndChoicesService;
            _mhpDevelopmentService = mhpDevelopmentService;
        }

        #region GetOptionsAndChoices
        public OptionsAndChoicesInfo GetOptionsAndChoicesInfo(OptionsAndChoicesParameters parameters)
        {
            var model = new OptionsAndChoicesInfo
            {
                SiteCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SiteCode.Description())
                    .RemoveSpecialCharacters(true),
                PlotCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description())
                    .RemoveSpecialCharacters(true),
                PageMode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PreviewDevice.Description())
                    .RemoveSpecialCharacters(true)
            };

            var propertyItem = _mhpDevelopmentService.GetProperty(model.SiteCode, model.PlotCode);
            var developmentItem = _mhpDevelopmentService.GetDevelopment(propertyItem);

            var pageReplacements = new Dictionary<string, string>
            {
                {Constants.OptionsAndChoices.MhpDevelopmentLinkToken, developmentItem?.Url()},
                {Constants.OptionsAndChoices.MhpPropertyLinkToken, propertyItem?.Url()},
                {Constants.OptionsAndChoices.MeetTheTeamToken, _mhpRepository.GetContactTeamUrl(developmentItem)}
            };

            if (parameters.IsAdminPlusPreviewMode)
            {
                model.IsPurchaser = true;
            }
            else
            {
                model.IsPurchaser = _mhpRepository.IsPropertyUserRoleAPurchaser(model.SiteCode, model.PlotCode);
            }

            if (model.IsPurchaser)
            {
                model.ChoicesToBeMadeText = _mhpRepository.GetFinalHtmlText(Context.Item[Templates.OptionAndChoices.Fields.ChoicesToBeMade], pageReplacements);
                model.ChoicesSubmittedText = _mhpRepository.GetFinalHtmlText(Context.Item[Templates.OptionAndChoices.Fields.ChoicesSubmitted], pageReplacements);
                model.InfoWithOptionsActiveHeader = Context.Item[Templates.OptionAndChoices.Fields.InfoSelectedWithOptionsActiveHeader];
            }
            else
            {
                model.ChoicesToBeMadeText = _mhpRepository.GetFinalHtmlText(Context.Item[Templates.OptionAndChoices.Fields.ChoicesToBeMadeNonInteractive], pageReplacements);
                model.ChoicesSubmittedText = _mhpRepository.GetFinalHtmlText(Context.Item[Templates.OptionAndChoices.Fields.ChoicesSubmittedNonInteractive], pageReplacements);
                model.InfoWithOptionsActiveHeader = Context.Item[Templates.OptionAndChoices.Fields.InfoSelectedWithOptionsActiveHeaderNonInteractive];
            }

            model.ConfirmButtonText = _dictionaryExtensions.Dictionary("/MhpOptionsAndChoices/ConfirmSelection", "Confirm selections");
            model.Language = Context.Item != null ? ItemExtensions.GetItemCurrentLanguage(Context.Item) : Context.Site.SiteInfo.Language;
            model.PageTitle = Context.Item[Foundation.BumbleBeeScSettings.Templates.PageTemplatesIds.Fields.PageTitle];
            model.PopupMessage = _mhpRepository.GetFinalHtmlText(Context.Item[Templates.OptionAndChoices.Fields.PopupMessage], pageReplacements);
            model.ThankYouMessage = _mhpRepository.GetFinalHtmlText(Context.Item[Templates.OptionAndChoices.Fields.ThankYouMessage], pageReplacements);
            model.ThankYouImage = Context.Item[Templates.OptionAndChoices.Fields.ThankYouPageImage];
            model.InfoSelected = Context.Item[Templates.OptionAndChoices.Fields.InfoSelected];
            model.InfoWithOptionsActive = Context.Item[Templates.OptionAndChoices.Fields.InfoSelectedWithOptionsActive];
            model.InfoWithOptionsActiveNonInteractive = Context.Item[Templates.OptionAndChoices.Fields.InfoSelectedWithOptionsActiveNonInteractive];

            return model;
        }

        public OptionsAndChoices GetOptionsAndChoices(OptionsAndChoicesParameters parameters)
        {
            var userEmail = !parameters.IsAdminPlusPreviewMode ? _mhpRepository.GetUserEmail() : string.Empty;
            var adminPlusData = _adminPlusOptionsAndChoicesService.GetOptionsAndChoices(userEmail, parameters);

            var options = new OptionsAndChoices();
            if (adminPlusData == null || adminPlusData.Success.Equals(false))
            {
                options.Success = false;
                options.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");

                return options;
            }

            // Set the over all selected state for Options
            if (adminPlusData.Status == 0)
            {
                options.SalesConfirmed = true;
            }

            // If user is type Assignee, disable ability to select Options, unless it is a Style Set
            if (!parameters.IsAdminPlusPreviewMode 
                && !_mhpRepository.IsPropertyUserRoleAPurchaser(parameters.SiteCode, parameters.PlotCode)
                && !adminPlusData.Styles.Any()
                )
            {
                adminPlusData.Categories.ForEach(option => option.Status = Constants.OptionsAndChoices.NotEditableOption);
                adminPlusData.Status = Constants.OptionsAndChoices.NotEditableOption;
            }

            parameters.SetType = options.DataType = adminPlusData.Styles.Any() ? Constants.OptionsAndChoices.DataTypeStyle : Constants.OptionsAndChoices.DataTypeScheme;
            options.Id = adminPlusData.Id;
            options.Status = adminPlusData.Status;

            switch (adminPlusData.Status)
            {
                case Constants.OptionsAndChoices.NotEditableOption:
                    options.ShowChoicesSubmitted = true;
                    break;
                case Constants.OptionsAndChoices.EditableOption:
                    options.ConfirmBtnAction =
                        GetConfirmButtonUrl(OptionsAndChoicesApiPath, parameters, Constants.OptionsAndChoices.IsConfirmed);
                    options.SaveAsDraftBtnAction = GetConfirmButtonUrl(OptionsAndChoicesApiPath, parameters, Constants.OptionsAndChoices.IsSavedAsDraft);
                    break;
            }

            if (adminPlusData.Styles.Any())
            {
                foreach (var style in adminPlusData.Styles)
                {
                    var selectedStylesheetValue = style.Selected ? adminPlusData.SelectedStyleset : string.Empty;
                    var optionStyle = new Styles()
                    {
                        Id = style.Id,
                        Selected = style.Selected,
                        Title = style.Title,
                        Schemes = GetSchemeList(style.Categories, parameters, true, selectedStylesheetValue)
                    };

                    options.Styles.Add(optionStyle);
                }
            }

            if (adminPlusData.Categories.Any())
            {
                options.Schemes = GetSchemeList(adminPlusData.Categories, parameters);
            }

            return options;
        }

        public Scheme GetSchemeWithOptionsData(OptionsAndChoicesParameters parameters, string schemeId)
        {
            var userEmail = !parameters.IsAdminPlusPreviewMode ? _mhpRepository.GetUserEmail() : string.Empty;
            var schemeWithOptions = _adminPlusOptionsAndChoicesService.GetOption(userEmail, parameters, schemeId);

            var scheme = new Scheme();

            if (schemeWithOptions == null || schemeWithOptions.Success.Equals(false))
            {
                scheme.Success = false;
                scheme.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");
                return scheme;
            }

            var optionsPage = _mhpRepository.GetMhpDynamicPage(parameters.IsAdminPlusPreviewMode
                ? Constants.OptionsAndChoices.OptionsAndChoicesPreviewPageItemPath
                : Constants.OptionsAndChoices.OptionsAndChoicesPageItemPath);
            var pageTitle = optionsPage?[Foundation.BumbleBeeScSettings.Templates.PageTemplatesIds.Fields.PageTitle];

            scheme.Id = schemeWithOptions.Id;
            scheme.Title = $"{pageTitle} - {schemeWithOptions.Title}";
            scheme.Image = schemeWithOptions.Image;
            scheme.Selected = schemeWithOptions.Selected;
            scheme.RoomTitle = schemeWithOptions.Title;
            scheme.BackButtonAction = GetOptionsAndChoicesApiUrl(OptionsAndChoicesApiPath, parameters);
            scheme.Status = schemeWithOptions.Status;

            if (scheme.Selected)
            {
                scheme.Description = optionsPage?[Templates.OptionAndChoices.Fields.RoomDescriptionSelected];
            }
            else
            {
                scheme.Description = optionsPage?[Templates.OptionAndChoices.Fields.RoomDescription];
            }

            //modal texts
            switch (scheme.Status)
            {
                case Constants.OptionsAndChoices.NotEditableOption:
                    scheme.ShowInfoSelected = true;
                    break;
                case Constants.OptionsAndChoices.EditableOption:
                    scheme.ShowInfoWithOptionsActive = true;
                    break;
            }

            foreach (var opt in schemeWithOptions.Options)
            {
                var option = new Option()
                {
                    Id = opt.Id,
                    Title = opt.Title,
                    Image = opt.Image,
                    Selected = opt.Selected,
                    Description = opt.Description,
                    Text = opt.Text,
                    Features = GetOptionFeatures(opt),
                    SaveSelectionButtonAction = GetConfirmButtonUrl(OptionsAndChoicesApiPath, parameters, Constants.OptionsAndChoices.IsSavedAsDraft)
                };
                scheme.Options.Add(option);
            }

            return scheme;
        }

        private List<Schemes> GetSchemeList(IEnumerable<AdminPlusCategory> categories, OptionsAndChoicesParameters parameters, bool isStyleSelection = false, string selectedStyleSheet = "")
        {
            var schemeList = new List<Schemes>();

            foreach (var category in categories)
            {

                var scheme = new Schemes()
                {
                    Id = category.Id,
                    Selected = category.Selected,
                    Title = category.Title,
                    Image = category.Image,
                    Description = category.Text,
                    ButtonText = category.Status.Equals(Constants.OptionsAndChoices.NotEditableOption)
                        ? _dictionaryExtensions.Dictionary("/MhpOptionsAndChoices/Buttons/View", "View")
                        : _dictionaryExtensions.Dictionary("/MhpOptionsAndChoices/Buttons/Edit", "Edit"),

                    ButtonAction = GetOptionApiUrl(OptionsApiPath, parameters, category.Id.ToString()),

                    ButtonTooltip = category.Status.Equals(Constants.OptionsAndChoices.NotEditableOption)
                        ? _dictionaryExtensions.Dictionary("/MhpOptionsAndChoices/Buttons/Tooltips/ViewOptions", "View options")
                        : _dictionaryExtensions.Dictionary("/MhpOptionsAndChoices/Buttons/Tooltips/EditOptions", "Edit options"),
                    SelectionText = GetOptionSelectedText(isStyleSelection, category.SelectedOption, selectedStyleSheet)
                };

                schemeList.Add(scheme);
            }

            return schemeList;
        }

        private string GetOptionSelectedText(bool isStyleSelection, string selectedOptionText, string selectedStyleSheet)
        {
            object[] dictionaryParams;

            if (!isStyleSelection)
            {
                dictionaryParams = !string.IsNullOrWhiteSpace(selectedOptionText) ? new object[] { selectedOptionText } : null;
            }
            else
            {
                dictionaryParams = !string.IsNullOrWhiteSpace(selectedOptionText) || !string.IsNullOrWhiteSpace(selectedStyleSheet)
                    ? new object[]
                {
                    $"{selectedStyleSheet} {selectedOptionText}"
                } : null;
            }

            return dictionaryParams != null
                ? _dictionaryExtensions.Dictionary(dictionaryParams,
                    "/MhpOptionsAndChoices/Selections/OptionSelected", "Option selected {0}").Trim()
                : string.Empty;
        }

        private static string GetOptionsAndChoicesApiUrl(string url, OptionsAndChoicesParameters parameters)
        {
            var queryStrings = new List<KeyValuePair<WebsiteQueryStrings, string>>();

            AddRequestParam(WebsiteQueryStrings.SiteCode, parameters.SiteCode, queryStrings);
            AddRequestParam(WebsiteQueryStrings.PlotCode, parameters.PlotCode, queryStrings);

            if (!parameters.IsAdminPlusPreviewMode)
            {
                AddRequestParam(WebsiteQueryStrings.Language, parameters.Language, queryStrings);
            }
            else
            {
                AddRequestParam(WebsiteQueryStrings.PreviewDevice, parameters.PageMode, queryStrings);
                AddRequestParam(WebsiteQueryStrings.SetId, parameters.SetId.ToString(), queryStrings);
                AddRequestParam(WebsiteQueryStrings.SetType, parameters.SetType, queryStrings);
            }

            return QueryStringsHelper.AppendQueryStrings(url, queryStrings, false);
        }

        private static string GetOptionApiUrl(string url, OptionsAndChoicesParameters parameters, string schemeId)
        {
            var queryStrings = new List<KeyValuePair<WebsiteQueryStrings, string>>();

            AddRequestParam(WebsiteQueryStrings.SetType, parameters.SetType, queryStrings);
            AddRequestParam(WebsiteQueryStrings.SchemeId, schemeId, queryStrings);
            AddRequestParam(WebsiteQueryStrings.SiteCode, parameters.SiteCode, queryStrings);
            AddRequestParam(WebsiteQueryStrings.PlotCode, parameters.PlotCode, queryStrings);

            if (!parameters.IsAdminPlusPreviewMode)
            {
                AddRequestParam(WebsiteQueryStrings.Language, parameters.Language, queryStrings);
            }
            else
            {
                AddRequestParam(WebsiteQueryStrings.PreviewDevice, parameters.PageMode, queryStrings);
                AddRequestParam(WebsiteQueryStrings.SetId, parameters.SetId.ToString(), queryStrings);
            }

            return QueryStringsHelper.AppendQueryStrings(url, queryStrings, false);
        }

        private static List<OptionFeature> GetOptionFeatures(AdminPlusOption option)
        {
            var opf = new List<OptionFeature>();

            if (!option.Features.Any())
            {
                return opf;
            }

            foreach (var adminFeature in option.Features)
            {
                var feature = new OptionFeature()
                {
                    Id = adminFeature.Id,
                    Title = adminFeature.Title,
                    Description = adminFeature.Description,
                    ToolTipDescription = adminFeature.ToolTipDescription,
                    ToolTipTitle = adminFeature.ToolTipTitle,
                    Image = adminFeature.Image,
                    PositionX = adminFeature.PositionX,
                    PositionY = adminFeature.PositionY
                };
                opf.Add(feature);
            }

            return opf;
        }

        private static string GetConfirmButtonUrl(string url, OptionsAndChoicesParameters parameters, string isConfirmed)
        {
            var queryStrings = new List<KeyValuePair<WebsiteQueryStrings, string>>();

            AddRequestParam(WebsiteQueryStrings.SiteCode, parameters.SiteCode, queryStrings);
            AddRequestParam(WebsiteQueryStrings.PlotCode, parameters.PlotCode, queryStrings);
            AddRequestParam(WebsiteQueryStrings.SetType, parameters.SetType, queryStrings);
            AddRequestParam(WebsiteQueryStrings.IsConfirmed, isConfirmed, queryStrings);

            if (!parameters.IsAdminPlusPreviewMode)
            {
                AddRequestParam(WebsiteQueryStrings.Language, parameters.Language, queryStrings);
            }
            else
            {
                AddRequestParam(WebsiteQueryStrings.PreviewDevice, parameters.PageMode, queryStrings);
                AddRequestParam(WebsiteQueryStrings.SetId, parameters.SetId.ToString(), queryStrings);
            }

            return QueryStringsHelper.AppendQueryStrings(url, queryStrings, false);
        }

        private static void AddRequestParam(WebsiteQueryStrings key, string value, ICollection<KeyValuePair<WebsiteQueryStrings, string>> queryStrings)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                queryStrings.Add(new KeyValuePair<WebsiteQueryStrings, string>(key, value));
            }
        }

        #endregion

        #region UpdateOptionsAndChoices

        public AdminPlusStatus SetAdminPlusOptionsAndChoicesScheme(SetOptionAndChoices options, OptionsAndChoicesParameters parameters, int isConfirmed)
        {
            var isConfirmedInPreviewMode = isConfirmed == 1 && parameters.IsAdminPlusPreviewMode;

            var result = SetModelForScheme(options, parameters, isConfirmedInPreviewMode, isConfirmed);

            if (result.Success.Equals(false))
            {
                result.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");
            }

            return result;
        }

        public AdminPlusStatus SetAdminPlusOptionsAndChoicesStyle(SetOptionAndChoices options, OptionsAndChoicesParameters parameters, int isConfirmed)
        {
            var isConfirmedInPreviewMode = isConfirmed == 1 && parameters.IsAdminPlusPreviewMode;

            var result = SetModelForStyle(options, parameters, isConfirmedInPreviewMode, isConfirmed);

            if (result.Success.Equals(false))
            {
                result.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");
            }

            return result;
        }

        private AdminPlusStatus SetModelForScheme(SetOptionAndChoices options, OptionsAndChoicesParameters parameters, bool isConfirmedInPreviewMode, int isConfirmed)
        {
            var userEmail = !parameters.IsAdminPlusPreviewMode ? _mhpRepository.GetUserEmail() : string.Empty;
            AdminPlusStatus result;
            if (isConfirmedInPreviewMode)
            {
                var adminPlusScheme = new PreviewAdminPlusSetScheme()
                {
                    UserEmail = userEmail,
                    Language = parameters.Language,
                    SiteCode = parameters.SiteCode,
                    PlotCode = parameters.PlotCode,
                    SetTypeCode = Constants.OptionsAndChoices.DataTypeScheme,
                    IsConfirmed = isConfirmed,
                    CategorySetId = options.CategorySetId,
                    SubmittedByCustomer = parameters.IsAdminPlusPreviewMode ? 0 : 1,
                    CategoryId = options.CategoryId,
                    OptionId = options.OptionId,
                    SendCustomerEmail = options.SendConfirmationEmail
                };
                result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesScheme(null, adminPlusScheme, parameters.IsAdminPlusPreviewMode, true);
            }
            else
            {
                var adminPlusScheme = new AdminPlusSetScheme()
                {
                    UserEmail = userEmail,
                    Language = parameters.Language,
                    SiteCode = parameters.SiteCode,
                    PlotCode = parameters.PlotCode,
                    SetTypeCode = Constants.OptionsAndChoices.DataTypeScheme,
                    IsConfirmed = isConfirmed,
                    CategorySetId = options.CategorySetId,
                    SubmittedByCustomer = parameters.IsAdminPlusPreviewMode ? 0 : 1,
                    CategoryId = options.CategoryId,
                    OptionId = options.OptionId
                };

                result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesScheme(adminPlusScheme, null, parameters.IsAdminPlusPreviewMode, false);
            }

            return result;
        }

        private AdminPlusStatus SetModelForStyle(SetOptionAndChoices options, OptionsAndChoicesParameters parameters, bool isConfirmedInPreviewMode, int isConfirmed)
        {
            var userEmail = !parameters.IsAdminPlusPreviewMode ? _mhpRepository.GetUserEmail() : string.Empty;

            AdminPlusStatus result;

            if (isConfirmedInPreviewMode)
            {
                var previewAdminPlusStyle = new PreviewAdminPlusSetStyle()
                {
                    UserEmail = userEmail,
                    Language = parameters.Language,
                    SiteCode = parameters.SiteCode,
                    PlotCode = parameters.PlotCode,
                    SetTypeCode = Constants.OptionsAndChoices.DataTypeStyle,
                    IsConfirmed = isConfirmed,
                    StyleSetId = options.StyleSetId,
                    SubmittedByCustomer = parameters.IsAdminPlusPreviewMode ? 0 : 1,
                    StyleId = options.StyleId,
                    CategoryId = options.CategoryId,
                    OptionId = options.OptionId,
                    SendCustomerEmail = options.SendConfirmationEmail
                };
                result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesStyle(null, previewAdminPlusStyle,
                    parameters.IsAdminPlusPreviewMode, true);
            }
            else
            {
                var adminPlusStyle = new AdminPlusSetStyle()
                {
                    UserEmail = userEmail,
                    Language = parameters.Language,
                    SiteCode = parameters.SiteCode,
                    PlotCode = parameters.PlotCode,
                    SetTypeCode = Constants.OptionsAndChoices.DataTypeStyle,
                    IsConfirmed = isConfirmed,
                    StyleSetId = options.StyleSetId,
                    SubmittedByCustomer = parameters.IsAdminPlusPreviewMode ? 0 : 1,
                    StyleId = options.StyleId,
                    CategoryId = options.CategoryId,
                    OptionId = options.OptionId
                };

                result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesStyle(adminPlusStyle, null, parameters.IsAdminPlusPreviewMode, false);
            }

            return result;
        }

        #endregion
    }
}