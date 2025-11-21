using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public const string ContactTypeYes = " Yes";
        public const string ContactTypeNo = " No";
        public const string DevelopmentListPlaceholder = "{0}";
        public const string NotApplicable = " N/A ";
        public const string EmptySpanTag = "<span></span>";
        public const string EmptyDivTag = "<div></div>";

        public static class EmailTemplate
        {
            public const string EmailTemplateRootData = "EmailTemplateRootData";
            public const string EmailTemplateRootDataDefault = "EmailTemplateRootDataDefault";
            public const string UserEmailTemplate = "UserEmailTemplate";
            public const string DynamicsErrorTemplate = "DynamicsErrorTemplate";
        }

        public static class DynamicsData
        {
            public const string PhasesFolder = "DynamicsDataPhasesPath";
            public const string PropertiesFolder = "DynamicsDataPropertiesPath";
            public const string DevelopmentsFolder = "DynamicsDataDevelopmentsPath";
            public const string DevelopmentIdFieldName = "Development Id";
            public const string CollectionMapsFolder = "DynamicsCollectionDataCollectionMapsPath";
            public const string CollectionIdFieldName = "Collection Id";
        }

        public static class Property
        {
            public const string ReservedStatus = "Reserved";
            public const string DisplayReservedStatusPath = "DisplayReservedStatusPath";
            public const string EstimatedCompletionStatus = "Completed";
            public const string QueryString = "?propertyid={0}&developmentid={1}";
            public const string PropertyPrice = "PropertyPrice";
            public const string PropertySquareFootage = "PropertySquareFootage";
            public const string PhaseId = "PhaseId";
            public const string PropertyEstimatedCompletion = "PropertyEstimatedCompletion";
            public const string PropertyEstimatedCompletionFrom = "PropertyEstimatedCompletionFrom";
            public const string ShowProperty = "True";
            public const string DescriptionConfiguration = "PropertiesDescriptionsConfigurations";
            public const string FeatureArticle = "PropertiesFeatureArticles";
            public const string DescriptionLabels = "PropertiesDescriptionLabels";
            public const string DescriptionLabelFloor = "PropertyDescriptionLabelFloor";
            public const string TitleFormat = "Property {0}, {1}";
            public const string PhaseNameLabel = "Phase Marketing Name";
            public const string PatternLabelToken = "{value}";
            public const string HelpToBuyStatus = "Yes";
            public const string EstimatedCompletionFieldName = "Completion Date";
        }

        public static class DevelopmentStatus
        {
            public const string Available = "DevelopmentAvailableStatusPath";
            public const string Forthcoming = "DevelopmentForthcomingStatusPath";
            public const string Completed = "DevelopmentCompletedStatusPath";
            public const string ReadyToMove = "DevelopmentReadyToMoveStatusPath";
        }

        public static class DevelopmentsListStatus
        {
            public const string Available = "Available";
            public const string Forthcoming = "Forthcoming";
            public const string Completed = "Completed";
            public const string ReadyToMove = "ReadyToMove";
            public const string Default = "Default";
            public const string AvailableForPortalFeed = "PortalFeed";
            public const string HelpToBuy = "HelpToBuy";
            public const string Commercial = "Commercial";
        }

        public static class IndexFields
        {
            public const string ItemId = "id_1";
            public const string Address = "address_s";
            public const string Status = "status_s";
            public const string DevelopmentCity = "developmentcity_s";
            public const string DevelopmentCityRaw = "developmentcityraw_s";
            public const string DevelopmentCounty = "developmentcounty_s";
            public const string PropertyId = "property_id_s";
            public const string DevelopmentId = "development_id_s";
            public const string DevelopmentLatitude = "latitude_s";
            public const string DevelopmentLongitude = "longitude_s";
            public const string DevelopmentMinPrice = "developmentminprice_d";
            public const string DevelopmentMaxPrice = "developmentmaxprice_d";
            public const string DevelopmentPropertyTypes = "developmentpropertytype_sm";
            public const string DynamicsDevelopmentId = "dynamicsdevelopmentid_s";
            public const string DynamicsPhaseId = "dynamicsphaseid_s";
            public const string DynamicsPropertyId = "dynamicspropertyid_s";
            public const string DevelopmentName = "developmentname_s";
            public const string Name = "compat_prefix__name_s";
            public const string PhaseId = "phase_id_s";
            public const string PhoneNumber = "phonenumber_s";
            public const string ParsedDevelopmentName = "parseddevelopmentname_s";

            public const string PropertyReleaseToInternet = "release_to_internet_s";
            public const string ReleaseToInternetDate = "release_to_internet_date_dt";

            public const string PropertyEstimatedCompletion = "property_estimated_completion_s";
            public const string PropertyEstimatedCompletionFrom = "property_estimated_completion_from_s";

            public const string PropertyStatus = "property_status_s";

            public const string PropertyReleaseStartDate = "property_release_start_date_dt";
            public const string PropertyReleaseEndDate = "property_release_end_date_dt";
            public const string PropertyPrice = "property_price_d";
            public const string PropertyType = "property_type_s";
            public const string PropertyNoOfBedrooms = "property_no_of_bedrooms_i";
            public const string PropertyStyle = "property_style_s";
            public const string PropertyFloor = "property_floor_s";
            public const string PropertyNumber = "property_number_s";
            public const string PropertyNoOfBathrooms = "property_no_of_bathrooms_s";
            public const string PropertySquareFootage = "property_square_footage_s";

            public const string PropertyShowPrice = "property_show_price_s";
            public const string PropertyHelpToBuy = "property_help_to_buy_s";

            public const string PhaseMarketingName = "phase_marketing_name_s";
            public const string AllTemplates = "_templates";
            public const string PropertySiteCode = "property_sitecode_s";
            public const string PropertyPlotCode = "property_plotcode_s";
            public const string Url = "itemurl_s";
            public const string IsAvailable = "is_available";
            public const string Created = "compat_prefix___created_dt";
            public const string UpdateDate = "update_date_dt";
            public const string DevelopmentHelpToBuy = "developmenthelptobuy_b";

            public const string TSTenure = "ts_tenure_s";
            public const string TSPeppercorn = "ts_peppercorn_s";
            public const string TSGroundRentPaidFrequency = "ts_ground_rent_paid_frequency_s";
            public const string TSGroundRentReviewPeriod = "ts_ground_rent_review_period_s";
            public const string TSServiceChargePaidFrequency = "ts_service_charge_paid_frequency_s";
            public const string TSServiceChargeReviewPeriod = "ts_service_charge_review_period_s";
            public const string TSAdditionalLiabilities = "ts_additional_liabilities_s";
            public const string TSBetweenUnitHolders = "ts_between_unit_holders_s";
            public const string TSBetweenUnitHoldersCommonholdAssociation = "ts_between_unit_holders_commonhold_association_s";
            public const string TSCouncil = "ts_council_s";
            public const string TSCouncilTaxBand = "ts_council_tax_band_s";

            public const string TSPropertyECT = "ts_property_ect";
            public const string TSPropertyPotentialECT = "ts_property_potential_ect";
            public const string TSGroundRent = "ts_ground_rent_d";
            public const string TSServiceChargeRate = "ts_service_charge_rate_d";
            public const string TSServiceChargeTotalAmount = "ts_service_charge_total_amount_d";
            public const string TSLeaseLength = "ts_lease_length_i";
            public const string TSShareBeingSold = "ts_share_being_sold_d";

            public const string CollectionPropertyMapID = "collection_property_id_s";
            public const string CollectionId = "collection_id_s";
        }

        public static class SettingsItems
        {
            public const string DevelopmentsRootPath = "DevelopmentsRootPath";
            public const string ContactLookupApiPath = "ContactLookupApiPath";
            public const string PropertyVirtualTourContentCardPath = "PropertyVirtualTourContentCardPath";
            public const string StrapLinePath = "StrapLinePath";
            public const string PropertyCoordinatesFolder = "PropertyCoordinatesFolder";
        }

        public static class DevelopmentMenuItems
        {
            public const string RegisterInterestPath = "DevelopmentRegisterInterestMenuItemPath";
        }

        public static class SearchBarFilters
        {
            public const string BedroomsFilterPath = "BedroomsFilterPath";
            public const string PriceFilterPath = "PriceFilterPath";
            public const string PropertyTypeFilterPath = "PropertyTypeFilterPath";
        }

        public static class SearchResultsSettings
        {
            public const int MaxNoOfResults = 1;
        }

        public static class GeoLocation
        {
            public const string GeoLocationRadiusInMiles = "GeoLocationRadiusInMiles";
            public const double MileValue = 1.609344;
            public const string MaxRelatedDevelopments = "MaxRelatedDevelopments";
        }

        public static class QuickMenuSaveSettings
        {
            public static readonly string SettingPath = "QuickMenuSaveSettings";
            public const string SaveAction = "save";
            public const string RemoveAction = "remove";
        }

        public static class Cookies
        {
            public const string RecentlyViewedDevelopments = "recentlyViewedDevelopments";
            public const int MaxNbForStoredDevelopmentsInCookie = 5;
            public const int MaxNbOfDevelopmentsDisplayedFromCookie = 4;
        }

        public static class AvailableUnits
        {
            public const string ValueOccupiersPath = "ValueOccupiersPath";
            public const string DefaultValueOccupiers = "Vacant";

            public static class PropertyName
            {
                public const string UnitTypes = "UnitTypes";
                public const string UnitOccupiersButton = "UnitOccupiersButton";
            }
        }

        public static class SearchFilters
        {
            public const string PricePlus = "+";
        }

        public static class SearchResultsPins
        {
            public const string DevelopmentsSearchResultsPins = "DevelopmentsSearchResultsPins";
        }

        public static class SearchResultsParameters
        {
            public const string Location = "location";
            public const string Price = "price";
            public const string PropertyType = "propertyType";
            public const string Bedrooms = "bedrooms";
            public const string IsUpdate = "isUpdate";
            public const string Longitude = "longitude";
            public const string Latitude = "latitude";
            public const string BoundaryEntityType = "boundaryEntiyType";
        }

        public static class DevelopmentsSaveSearchesSettings
        {
            public const string SaveAction = "save";
            public const string CreateAlert = "alert";
            public const string QueryStringValue = "1";
        }

        public static class PlaceholderKeys
        {
            public const string DevelopmentsForm = "phDevelopmentsForm";
            public const string NavigationSearchBar = "/phHeader/phDevelopmentsSearchBar";
            public const string SimpleCarousel = "phSimpleCarousel";
        }

        public static class HtmlIds
        {
            public const string NavigationSearchBoxContainer = "navigationSearchBoxContainer";
            public const string NavigationSearchBox = "navigationSearchBox";
            public const string SearchBoxContainer = "searchBoxContainer";
            public const string SearchBox = "searchBox";
        }

        public static class IndexingEvenHandler
        {
            public const string PropertiesWebIndex = "PropertiesWebIndex";
            public const string DevelopmentsPagesWebIndex = "DevelopmentsPagesWebIndex";
        }

        public static class PropertyFloorPlan
        {
            public const string Folder = "PropertiesFloorPlanMediaFolderPath";
        }

        public static class PropertiesTableSettings
        {
            public const string DefaultNoOfPropertiesInTable = "DefaultNoOfPropertiesInTable";
        }

        public static class RegisterInterestForm
        {
            public const string RegisterInterestEmailTemplateSetting = "RegisterInterestFormEmailTemplate";
            public const string RegisterInterestUserEmailTemplateSetting = "RegisterInterestUserFormEmailTemplate";
            public const string FromToken = "{{From}}";
            public const string EmailSentDateToken = "{{EmailSentDate}}";
            public const string ToToken = "{{To}}";
            public const string SubjectToken = "{{Subject}}";
            public const string DevelopmentNameToken = "{{DevelopmentName}}";
            public const string DevelopmentIdToken = "{{DevelopmentId}}";
            public const string PhaseDetailsToken = "{{PhaseDetails}}";
            public const string PropertyDetailsToken = "{{PropertyDetails}}";
            public const string CustomerNameToken = "{{CustomerName}}";
            public const string CustomerEmailAddressMailToToken = "{{CustomerEmailAddressMailTo}}";
            public const string CustomerEmailAddressToken = "{{CustomerEmailAddress}}";
            public const string CustomerPhoneNumberToken = "{{CustomerPhoneNumber}}";
            public const string MessageToken = "{{Message}}";
            public const string ViewingDateToken = "{{ViewingDate}}";
            public const string ViewingCallbackTimeToken = "{{ViewingCallbackTime}}";
            public const string BrochuresToken = "{{Brochures}}";
            public const string ContactByEmailValueToken = "{{ContactByEmailValue}}";
            public const string ContactByPhoneValueToken = "{{ContactByPhoneValue}}";
            public const string ContactByPostValueToken = "{{ContactByPostValue}}";
            public const string ContactByTextValueToken = "{{ContactByTextValue}}";
            public const string UrlToken = "{{Url}}";
            public const string TrackingDetailsToken = "{{TrackingDetails}}";
            public const string ContactFullAddressToken = "{{FullAddress}}";
            public const string ViewingVisitType = "{{VisitType}}";

            public const string ContactTypeIsEmail = "email";
            public const string ContactTypeIsPhone = "phone";
            public const string ContactTypeIsPost = "post";
            public const string ContactTypeIsText = "text message";

            public const string HideSectionViewing = "{{hidesectionviewing}}";
            public const string ShowNoOptionSelectedSectionViewing = "{{shownooptionselectedsectionviewing}}";
            public const string HideSectionCallBack = "{{hidesectioncallback}}";
            public const string ShowNoOptionSelectedSectionCallBack = "{{shownooptionselectedsectioncallback}}";

            public const string RecommendAFriendEmail = "{{RecommendAFriendEmail}}";

            public const string HideInlineStyle =
                "display:none;width:0px;max-height:0px;overflow:hidden;mso-hide:all;height:0;font-size:0;max-height:0;line-height:0;margin:0 auto;";

            public const string OptionNotSelected = "{{OptionNotSelected}}";

            //RegisterInterestUserEmailTemplate
            public const string FirstName = "{{FirstName}}";
            public const string LastName = "{{LastName}}";
            public const string PropertiesTableUrl = "{{PropertiesTableUrl}}";
            public const string PropertiesTableButtonLabel = "{{PropertiesTableButtonLabel}}";
            public const string DevelopmentSearchImage = "{{DevelopmentSearchImage}}";
            public const string DevelopmentSearchImageAlt = "{{DevelopmentSearchImageAlt}}";
            public const string DevelopmentAddress = "{{DevelopmentAddress}}";
            public const string SocialItems = "SocialItems";
            public const string RegisterInterestLeftData = "{{RegisterInterestLeftData}}";
            public const string BrandLogo = "{{BrandLogo}}";
            public const string BrandLogoAlt = "{{BrandLogoAlt}}";
            public const string OurVisionLogo = "{{OurVisionLogo}}";
            public const string OurVisionLink = "{{OurVisionLink}}";
            public const string LogoLink = "{{LogoLink}}";
            public const string DisclaimerHeader = "{{DisclaimerHeader}}";
            public const string Disclaimer = "{{Disclaimer}}";
            public const string AccessMyHomeImage = "{{AccessMyHomeImage}}";
            public const string MyHomeSignInImage = "{{MyHomeSignInImage}}";
            public const string PropertyType = "{{PropertyType}}";
            public const string PropertyPrice = "{{PropertyPrice}}";
            public const string AccessMyHomeLink = "{{AccessMyHomeLink}}";
            public const string MyHomeCreateAccountLink = "{{MyHomeCreateAccountLink}}";
            public const string SignInLink = "{{SignInLink}}";
            public const string UnsubscribeLink = "{{UnsubscribeLink}}";
            public const string SearchAndAlertsImage = "{{SearchAndAlertsImage}}";
            public const string SavedPropertiesImage = "{{SavedPropertiesImage}}";
            public const string MortgageCalculatorImage = "{{MortgageCalculatorImage}}";
            public const string TermsAndConditionsLink = "{{TermsAndConditionsLink}}";
            public const string PrivacyPolicyLink = "{{PrivacyPolicyLink}}";
            public const string ViewPropertiesButton = "{{ViewPropertiesButton}}";
            public const string ViewDevelopment = "{{ViewDevelopment}}";
            public const string RegexRuleForTrackingCookie = @"[^&=._\-()0-9a-zA-Z\s,]";
            public const string DevelopmentItemType = "Development";
            public const string PropertyItemType = "Property";
            public const string PhaseItemType = "Phase";
            public const string LandingPageItemType = "LandingPage";
            public const string DevelopmentNameForThankYouMessage = "{{DevelopmentNameForThankYouMessage}}";
            public const string ViewingRadioButtonTitle = "{{ViewingRadioButtonTitle}}";

            public const string NullValue = "NULL";

            public const string DateDocFormatter = "dd MMMM yyyy";

            public static class FormFieldsNames
            {
                public const string EmailAddress = "EmailAddress";
                public const string ConfirmEmail = "ConfirmEmail";
                public const string DevelopmentEmail = "DevelopmentEmail";
                public const string CurrentPageUrl = "CurrentPageURL";
                public const string DynamicDevelopmentId = "DynamicDevelopmentId";
                public const string FirstName = "FirstName";
                public const string Surname = "Surname";
                public const string PhoneNoOpt = "PhoneNoOpt";
                public const string CheckboxRequestViewing = "CheckboxRequestViewing";
                public const string CheckBoxCallBack = "CheckBoxCallBack";
                public const string CheckboxRequestBrochure = "CheckboxRequestBrochure";
                public const string ArrangeViewingDate = "ArrangeViewingDate";
                public const string PhoneNoMandatory = "PhoneNoMandatory";
                public const string CallbackTimeRadioButtons = "CallbackTimeRadioButtons";
                public const string BrochureName = "brochureName";
                public const string BrochurePostcode = "postcode_brochure";
                public const string CheckboxListRequestBrochure = "Checkbox List Request Brochure";
                public const string FirstAddressLine = "FirstAddressLine";
                public const string SecondAddressLine = "SecondAddressLine";
                public const string Town = "Town";
                public const string County = "County";
                public const string Postcode = "Postcode";
                public const string Countries = "Countries";
                public const string AgreeTerms = "AgreeTerms";
                public const string ContactAboutNews = "ContactAboutNews";
                public const string ContactTypeList = "ContactTypeList";
                public const string VisitType = "VisitTypeRadioButtons";
                public const string ValueProperty = "Value";
                public const string RecommendFriendEmail = "RecommendFriendEmail";
                public const string GAClientID = "GAClientID";
            }
        }

        public static class LandingPageForm
        {
            public const string FromToken = "{{From}}";
            public const string EmailSentDateToken = "{{EmailSentDate}}";
            public const string ToToken = "{{To}}";
            public const string SubjectToken = "{{Subject}}";
            public const string DevelopmentNameToken = "{{DevelopmentName}}";
            public const string DevelopmentIdToken = "{{DevelopmentId}}";
            public const string PhaseDetailsToken = "{{PhaseDetails}}";
            public const string PropertyDetailsToken = "{{PropertyDetails}}";
            public const string CustomerNameToken = "{{CustomerName}}";
            public const string CustomerEmailAddressMailToToken = "{{CustomerEmailAddressMailTo}}";
            public const string CustomerEmailAddressToken = "{{CustomerEmailAddress}}";
            public const string CustomerPhoneNumberToken = "{{CustomerPhoneNumber}}";
            public const string MessageToken = "{{Message}}";
            public const string ViewingDateToken = "{{ViewingDate}}";
            public const string ViewingCallbackTimeToken = "{{ViewingCallbackTime}}";
            public const string BrochuresToken = "{{Brochures}}";
            public const string ContactByEmailValueToken = "{{ContactByEmailValue}}";
            public const string ContactByPhoneValueToken = "{{ContactByPhoneValue}}";
            public const string ContactByPostValueToken = "{{ContactByPostValue}}";
            public const string ContactByTextValueToken = "{{ContactByTextValue}}";
            public const string UrlToken = "{{Url}}";
            public const string TrackingDetailsToken = "{{TrackingDetails}}";
            public const string ContactFullAddressToken = "{{FullAddress}}";
            public const string ViewingVisitType = "{{VisitType}}";

            public const string ContactTypeIsEmail = "email";
            public const string ContactTypeIsPhone = "phone";
            public const string ContactTypeIsPost = "post";
            public const string ContactTypeIsText = "text message";

            public const string HideSectionViewing = "{{hidesectionviewing}}";
            public const string ShowNoOptionSelectedSectionViewing = "{{shownooptionselectedsectionviewing}}";
            public const string HideSectionCallBack = "{{hidesectioncallback}}";
            public const string ShowNoOptionSelectedSectionCallBack = "{{shownooptionselectedsectioncallback}}";

            public const string RecommendAFriendEmail = "{{RecommendAFriendEmail}}";

            public const string HideInlineStyle =
                "display:none;width:0px;max-height:0px;overflow:hidden;mso-hide:all;height:0;font-size:0;max-height:0;line-height:0;margin:0 auto;";

            public const string OptionNotSelected = "{{OptionNotSelected}}";

            //LandingFormUserEmailTemplate
            public const string FirstName = "{{FirstName}}";
            public const string LastName = "{{LastName}}";
            public const string PropertiesTableUrl = "{{PropertiesTableUrl}}";
            public const string PropertiesTableButtonLabel = "{{PropertiesTableButtonLabel}}";
            public const string DevelopmentSearchImage = "{{DevelopmentSearchImage}}";
            public const string DevelopmentSearchImageAlt = "{{DevelopmentSearchImageAlt}}";
            public const string DevelopmentAddress = "{{DevelopmentAddress}}";
            public const string SocialItems = "SocialItems";
            public const string RegisterInterestLeftData = "{{RegisterInterestLeftData}}";
            public const string BrandLogo = "{{BrandLogo}}";
            public const string BrandLogoAlt = "{{BrandLogoAlt}}";
            public const string OurVisionLogo = "{{OurVisionLogo}}";
            public const string OurVisionLink = "{{OurVisionLink}}";
            public const string LogoLink = "{{LogoLink}}";
            public const string DisclaimerHeader = "{{DisclaimerHeader}}";
            public const string Disclaimer = "{{Disclaimer}}";
            public const string AccessMyHomeImage = "{{AccessMyHomeImage}}";
            public const string MyHomeSignInImage = "{{MyHomeSignInImage}}";
            public const string PropertyType = "{{PropertyType}}";
            public const string PropertyPrice = "{{PropertyPrice}}";
            public const string AccessMyHomeLink = "{{AccessMyHomeLink}}";
            public const string MyHomeCreateAccountLink = "{{MyHomeCreateAccountLink}}";
            public const string SignInLink = "{{SignInLink}}";
            public const string UnsubscribeLink = "{{UnsubscribeLink}}";
            public const string SearchAndAlertsImage = "{{SearchAndAlertsImage}}";
            public const string SavedPropertiesImage = "{{SavedPropertiesImage}}";
            public const string MortgageCalculatorImage = "{{MortgageCalculatorImage}}";
            public const string TermsAndConditionsLink = "{{TermsAndConditionsLink}}";
            public const string PrivacyPolicyLink = "{{PrivacyPolicyLink}}";
            public const string ViewPropertiesButton = "{{ViewPropertiesButton}}";
            public const string ViewDevelopment = "{{ViewDevelopment}}";
            public const string RegexRuleForTrackingCookie = @"[^&=._\-()0-9a-zA-Z\s,]";
            public const string DevelopmentItemType = "Development";
            public const string PropertyItemType = "Property";
            public const string PhaseItemType = "Phase";
            public const string LandingPageItemType = "LandingPage";
            public const string DevelopmentNameForThankYouMessage = "{{DevelopmentNameForThankYouMessage}}";
            public const string ViewingRadioButtonTitle = "{{ViewingRadioButtonTitle}}";

            public const string NullValue = "NULL";

            public const string DateDocFormatter = "dd MMMM yyyy";

            public static class FormFieldsNames
            {
                public const string EmailAddress = "EmailAddress";
                public const string ConfirmEmail = "ConfirmEmail";
                public const string CurrentPageUrl = "CurrentPageURL";
                public const string FirstName = "FirstName";
                public const string Surname = "Surname";
                public const string PhoneNoOpt = "PhoneNoOpt";
                public const string CheckboxRequestViewing = "CheckboxRequestViewing";
                public const string CheckBoxCallBack = "CheckBoxCallBack";
                public const string CheckboxRequestBrochure = "CheckboxRequestBrochure";
                public const string ArrangeViewingDate = "ArrangeViewingDate";
                public const string PhoneNoMandatory = "PhoneNoMandatory";
                public const string CallbackTimeRadioButtons = "CallbackTimeRadioButtons";
                public const string CheckboxListRequestBrochure = "Checkbox List Request Brochure";
                public const string BrochureName = "brochureName";
                public const string BrochurePostcode = "postcode_brochure";
                public const string FirstAddressLine = "FirstAddressLine";
                public const string SecondAddressLine = "SecondAddressLine";
                public const string Town = "Town";
                public const string County = "County";
                public const string Postcode = "Postcode";
                public const string Countries = "Countries";
                public const string AgreeTerms = "AgreeTerms";
                public const string ContactAboutNews = "ContactAboutNews";
                public const string ContactTypeList = "ContactTypeList";
                public const string VisitType = "VisitTypeRadioButtons";
                public const string ValueProperty = "Value";
                public const string RecommendFriendEmail = "RecommendFriendEmail";
                public const string GAClientID = "GAClientID";
                public const string EmailTemplateFolder = "EmailTemplateFolder";
            }
        }

        public static class GdprTypes
        {
            public const string Email = "email";
            public const string Phone = "phone";
            public const string Text = "text";
            public const string Post = "post";
        }

        public static class PortfolioRequestForm
        {
            public const string PortfolioRequestEmailTemplateSetting = "PortfolioRequestFormEmailTemplate";
            public const string PortfolioRequestUserEmailTemplateSetting = "PortfolioRequestUserFormEmailTemplate";

            public const string NullValue = "NULL";
            public const string DateDocFormatter = "dd MMMM yyyy";
            public const string RegexRuleForTrackingCookie = @"[^&=._\-()0-9a-zA-Z\s,]";

            public const string ContactTypeIsEmail = "email";
            public const string ContactTypeIsPhone = "phone";
            public const string ContactTypeIsPost = "post";
            public const string ContactTypeIsText = "text message";

            public const string Digital = "digital";
            public const string Printed = "printed";

            public static class Types
            {
                public const string PDF = "PDF";
                public const string Post = "Post";
            }

            public static class TypesDescription
            {
                public const string PDF = "Digital Copy";
                public const string Post = "Printed Copy";
            }

            public static class Placeholders
            {
                public const string FirstName = "{{FirstName}}";
                public const string LastName = "{{LastName}}";
                public const string DeliveryAddress = "{{DeliveryAddress}}";
                public const string FirstAddressLine = "{{FirstAddressLine}}";
                public const string SecondAddressLine = "{{SecondAddressLine}}";
                public const string Town = "{{Town}}";
                public const string County = "{{County}}";
                public const string Postcode = "{{Postcode}}";
                public const string Country = "{{Country}}";
                public const string CustomerPhoneNumber = "{{CustomerPhoneNumber}}";
                public const string EmailAddress = "{{EmailAddress}}";
                public const string ContactByEmailValue = "{{ContactByEmailValue}}";
                public const string ContactByPhoneValue = "{{ContactByPhoneValue}}";
                public const string ContactByPostValue = "{{ContactByPostValue}}";
                public const string ContactByTextValue = "{{ContactByTextValue}}";
                public const string PortfolioType = "{{PortfolioType}}";
                public const string PrivacyPolicyLink = "{{PrivacyPolicyLink}}";
                public const string TermsAndConditionsLink = "{{TermsAndConditionsLink}}";
                public const string SignInLink = "{{SignInLink}}";
                public const string UnsubscribeLink = "{{UnsubscribeLink}}";
                public const string PortfolioMagazinePDFLink = "{{PortfolioMagazinePDFLink}}";
                public const string PortfolioMagazinePDFLinkText = "{{PortfolioMagazinePDFLinkText}}";
                public const string DisclaimerHeader = "{{DisclaimerHeader}}";
                public const string Disclaimer = "{{Disclaimer}}";
                public const string OurVisionLink = "{{OurVisionLink}}";
                public const string OurVisionLogo = "{{OurVisionLogo}}";
                public const string LogoLink = "{{LogoLink}}";
                public const string AccessMyHomeImage = "{{AccessMyHomeImage}}";
                public const string MyHomeSignInImage = "{{MyHomeSignInImage}}";
                public const string MyHomeCreateAccountLink = "{{MyHomeCreateAccountLink}}";
                public const string TrackingDetailsToken = "{{TrackingDetails}}";
                public const string SearchAndAlertsImage = "{{SearchAndAlertsImage}}";
                public const string SavedPropertiesImage = "{{SavedPropertiesImage}}";
                public const string MortgageCalculatorImage = "{{MortgageCalculatorImage}}";
                public const string MemoTitlePortfolioType = "{{MemoTitlePortfolioType}}";
                public const string MemoAddress = "{{MemoAddress}}";
                public const string TableRowContent = "{{TableRowContent}}";
                public const string ThankYouRow = "{{ThankYouRow}}";
                public const string DeliveryRow = "{{DeliveryRow}}";
                public const string DeliveryAddressRow = "{{DeliveryAddressRow}}";
                public const string ElectronicDownloadRow = "{{ElectronicDownloadRow}}";
            }

            public static class FormFieldsNames
            {
                public const string FirstName = "FirstName";
                public const string Surname = "Surname";
                public const string FirstAddressLine = "FirstAddressLine";
                public const string SecondAddressLine = "SecondAddressLine";
                public const string Town = "Town";
                public const string County = "County";
                public const string PostCode = "Postcode";
                public const string Countries = "Countries";
                public const string EmailAddress = "EmailAddress";
                public const string ConfirmEmail = "ConfirmEmail";
                public const string PhoneNoOpt = "PhoneNoOpt";
                public const string PhoneNoMandatory = "PhoneNoMandatory";
                public const string ContactTypeList = "ContactTypeList";
                public const string PortfolioType = "PortfolioType";
                public const string GAClientID = "GAClientID";
            }
        }

        public static class SearchHistory
        {
            public const string SearchHistoryCookieExpirationDays = "SearchHistoryCookieExpirationDays";
            public const string SearchHistoryFormatDate = "dd MMMM yyyy";
        }

        public static class SavedFavoritesList
        {
            public const string Actions = "actions";
            public const string DevelopmentName = "developmentname";
            public const string DevelopmentStatus = "developmentstatus";
            public const string DevelopmentPriceRange = "developmentpricerange";
            public const string DevelopmentType = "developmenttype";
            public const string DevelopmentPhoneNo = "developmentphone";
            public const string DevelopmentLocation = "developmentlocation";
            public const string DeleteApiPath = "DeleteApiPath";

            public const string PhaseDevelopmentName = "phasedevelopmentname";
            public const string PhaseName = "phasename";
            public const string PhaseLocation = "phaselocation";
            public const string PhasePriceRange = "phasepricerange";
            public const string PhaseType = "phasetype";
            public const string PhaseStatus = "phasestatus";
            public const string PhasePhoneNo = "phasephoneno";

            public const string PropertyDevelopmentName = "propertydevelopmentname";
            public const string PropertyNumber = "propertyno";
            public const string PropertyBedrooms = "propertybedrooms";
            public const string PropertyPrice = "propertypricerange";
            public const string PropertyType = "propertytype";
            public const string PropertyPhaseName = "propertyphase";
            public const string PropertyStatus = "propertystatus";

            public const string tabHashValueDev = "#savedDev";
            public const string tabHashValuePhase = "#savedPhase";
            public const string tabHashValueProp = "#savedProp";
        }

        public static class SessionSettings
        {
            public const string SessionExpiredErrorMessage = "User Session expired. Forcing user to log in again. ";
        }

        public static class LocalArea
        {
            public const string ApplyButtonAriaLabelDictionaryPath = "ApplyButtonAriaLabelDictionaryPath";
            public const string ApplyButtonAriaLabel = "Apply selected points of interest";

            public const string ApplyButtonLabelDictionaryPath = "ApplyButtonLabelDictionaryPath";
            public const string ApplyButtonLabel = "Apply";

            public const string ButtonOnMobileDictionaryPath = "ButtonOnMobileDictionaryPath";
            public const string ButtonOnMobile = "Filter";

            public const string ButtonOnMobileAriaLabelDictionaryPath = "ButtonOnMobileAriaLabelDictionaryPath";
            public const string ButtonOnMobileAriaLabel = "Filter Local Area points of interest";

            public const string CancelButtonAriaLabelDictionaryPath = "CancelButtonAriaLabelDictionaryPath";
            public const string CancelButtonAriaLabel = "Cancel selected points of interest";

            public const string CancelButtonLabelDictionaryPath = "CancelButtonLabelDictionaryPath";
            public const string CancelButtonLabel = "Cancel";

            public const string ClearAllLabelDictionaryPath = "ClearAllLabelDictionaryPath";
            public const string ClearAllLabel = "Clear All";

            public const string InstructionTagLine = "Show points of interest";

            public const string SelectAllLabelDictionaryPath = "SelectAllLabelDictionaryPath";
            public const string SelectAllLabel = "Select All";

            public const int MaxPins = 10;
        }

        public static class EmailNotification
        {
            public const string EmailNotificationTemplate = "EmailNotificationTemplate";

            public const int MaxDevelopmentsOnARow = 2;
            public const int DefaultPropertiesNrInTheTemplate = 2;
            public const string TokenEndDelimitator = "}}";

            public const string DevMainContainerId = "dev-container";
            public const string DevRowClass = "dev-row";
            public const string DevColumnContainerClass = "dev-col-container";
            public const string DevColumnClass = "dev-column";
            public const string PropRowClass = "prop-row";

            public const string UTMContent = "utm_content";

            public static class Tokens
            {
                public const string DevelopmentsCount = "{{DevelopmentsCount}}";
                public const string PropertiesCount = "{{PropertiesCount}}";
                public const string SearchText = "{{SearchText}}";

                public const string DevelopmentImage = "{{DevelopmentImage}}";
                public const string DevelopmentName = "{{DevelopmentName}}";
                public const string DevelopmentLink = "{{DevelopmentLink}}";
                public const string DevelopmentImageAlt = "{{DevelopmentImageAlt}}";
                public const string PropertyNr = "{{PropertyNr}}";
                public const string PropertyBeds = "{{PropertyBeds}}";
                public const string PropertyPrice = "{{PropertyPrice}}";
                public const string PropertyLink = "{{PropertyLink}}";

                public const string FullResultsLink = "{{FullResultsLink}}";

                public const string MarketingEmailSubjectLine = "{{MarketingEmailSubjectLine}}";
                public const string MarketingTrackingTokenStatic = "{{MarketingTrackingTokenStatic}}";
                public const string MarketingTrackingTokenDynamic = "{{MarketingTrackingTokenDynamic}}";
            }
        }

        public static class DevelopmentsSearchBar
        {
            public const string DevelopmentSearchBar = "DevelopmentSearchBar";
        }

        public static class DynamicsDuplicationsSystemTask
        {
            public const string DynamicsDuplicationsTaskSystemEmailSettings = "DynamicsDuplicationsTaskSystemEmail";

            public const string TaskRunDate = "{{taskRunDate}}";
            public const string TaskRunFormatDate = "dd MMMM yyyy HH:mm";
            public const string EmailTokenDevsTable = "{{devsDuplicateTable}}";
            public const string EmailTokenPhasesTable = "{{phasesDuplicateTable}}";
            public const string EmailTokenPropsTable = "{{propsDuplicateTable}}";
            public const string DataTableNewColumnPropertyPublished = "PropertyPublished";
            public const string NoEmailDataAvailable = "No results";
            public const string TableAttribute = @"<table role=""presentation"" border=""1"" align=""center"" valign=""middle"" cellpadding=""1"" cellspacing=""0"">";
            public const string TableThAttribute = @"<th align=""center"" valign=""middle"">";
            public const string TableTdAttribute = @"<td align=""center"" valign=""baseline"">";
        }

        public static class SQLTimeoutValues
        {
            public const string ConnectionTimeout = "SQL_CONNECTION_TIMEOUT";
            public const string CommandTimeout = "SQL_COMMAND_TIMEOUT";
        }

        public static class BusinessSchema
        {
            public const string PriceRangeToken = "{{priceRange}}";
            public const string TelephoneNumberToken = "{{telephoneNumber}}";
            public const string DescriptionToken = "{{shortDescription}}";
            public const string PostCodeToken = "{{postCode}}";
            public const string ImageToken = "{{developmentImage}}";
            public const string AddressToken = "{{address}}";
            public const string CountyToken = "{{developmentCountyName}}";
            public const string TownToken = "{{developmentTownName}}";
            public const string NameToken = "{{developmentName}}";
        }

        public static class TradingStandards
        {
            public const string Freehold = "Freehold";
            public const string Leasehold = "Leasehold";
            public const string SharedOwnership = "Shared Ownership";
            public const string Commonhold = "Commonhold";
            public const string Peppercorn = "Peppercorn";
            public const string InPeppercornState = "Yes";
            public const string Tenure = "Tenure";
            public const string LeaseLength = "Length of Lease (years)";
            public const string GroundRent = "Current Ground Rent (£ per annum)";
            public const string GroundRentPaidFrequency = "Frequency of Ground Rent Payments";
            public const string GroundRentReviewPeriod = "Ground Rent Review";
            public const string Council = "Local Authority";
            public const string CouncilTaxBand = "Council Tax Band";
            public const string ServiceChargeRate = "Est. Service Charge Rate (£ per sqft per annum)";
            public const string ServiceChargeRateTotal = "Est. Service Charge Total Amount (£ per annum)";
            public const string ServiceChargeFrequency = "Frequency of Service Charge Payments";
            public const string ServiceChargeReviewPeriod = "Service Charge Review";
            public const string ShareBeingSold = "Share Being Sold (%)";
            public const string AdditionalLiabilities = "Additional Liabilities or Obligations";
            public const string BetweenUnitHolders = "Between Unit Holders";
            public const string BetweenUnitHoldersCommonAssociation = "Between Unit holders and the Commonhold Association";
        }

        public static class SubmenuDevelopmentPaths
        {
            public static readonly string DevelopmentsMenuSettingsPath = "/Home/SiteSettings/NavigationSettings/DevelopmentsMenus/DevelopementPageMenu";
        }

        public static class VisitType
        {
            public static readonly string SiteTour = "Site Tour";
            public static readonly string VirtualTour = "Virtual Tour";
            public static readonly string Site = "site";
        }

        public static class Development
        {
            public static readonly string NoPropertiesMessageDevelopmentList = "/NoPropertiesMessageDevelopmentList";
            public static readonly string NoPropertiesText = "No properties available";
        }

        public static class TemplateIds
        {
            public const string DevelopmentCountyPageId = "{3E5944D8-921E-4A53-AD96-8664D5EDB525}";
            public const string DevelopmentCityPageId = "{7C9A78B1-C65D-44AC-A024-42758F997313}";
            public const string OtherDevelopmentsProjectsId = "{A0C54AED-9948-473D-B665-2491DADA89A1}";
            public const string CommercialUnitsId = "{D2F1D81F-910A-4DD6-956E-B38F8E4CFDD8}";
            public const string CompletedId = "{DA7E51E3-7C52-43A5-A1B7-D40A853B29A0}";
            public const string ForthcomingId = "{A3B11FAC-137E-4895-8A23-37C0D32C4510}";
            public const string ReadyToMoveId = "{423C8550-8712-4CA6-B1E1-F92DCACFEBE4}";
        }

        public static class PreloadDevelopmentsControls
        {
            public static class HTMLTemplateTokens
            {
                public const string CityName = "{{city-name}}";
                public const string CityNameHrefLink = "{{city-name-href-link}}";

                public const string DevelopmentId = "{{development-id}}";
                public const string DevelopmentUrl = "{{development-url}}";
                public const string DevelopmentName = "{{development-name}}";
                public const string DevelopmentAddress = "{{development-address}}";
                public const string DevelopmentStatus = "{{development-status}}";

                public const string PreviewImageAlt = "{{preview-image-alt}}";
                public const string PreviewImagePath = "{{preview-image-path}}";

                public const string UnitIconPath = "{{unit-icon-path}}";
                public const string UnitIconAlt = "{{unit-icon-alt}}";
                public const string UnitTypes = "{{unit-types}}";

                public const string HomeIconPath = "{{home-icon-path}}";
                public const string HomeIconAlt = "{{home-icon-alt}}";

                public const string CurrencyIconPath = "{{currency-icon-path}}";
                public const string CurrencyIconAlt = "{{currency-icon-alt}}";

                public const string PriceRange = "{{price-range}}";

                public const string CallTrackingNumberHrefTel = "{{call-tracking-number-hreftel}}";
                public const string CallTrackingNumber = "{{call-tracking-number}}";

                public const string ShortDescription = "{{short-description}}";

                public const string PropertyTypes = "{{property-types}}";
                public const string CTAButtonViewProperties = "{{cta-button-view-properties}}";
                public const string ViewPropertiesLabel = "{{view-properties-label}}";
                public const string PropertyTableWrapper = "{{property-table-wrapper}}";

                public const string ViewButtonUrl = "{{view-button-url}}";
                public const string ViewButtonName = "{{view-button-name}}";
            }
        }

        public static class SiteSettings
        {
            public static class Video
            {
                public const string DefaultHeight = "VideoDefaultHeight";
                public const string DefaultWidth = "VideoDefaultWidth";
            }

            public static class MarketingSiteSettings
            {
                public const string PortfolioRequestConfirmationForm = "{600D5698-8BD2-4FEB-A3B5-3ABCCE1C5F8F}";
                public const string PortfolioRequestConfirmationEmail = "{28E5830B-6E3A-43D2-BFF5-8E2CC83BEADE}";

                public const string RegisterInterestConfirmationForm = "{A3FDFD26-A8EC-48BE-8763-3FABECC5796A}";
                public const string RegisterInterestConfirmationEmail = "{4199E124-4EA0-4710-83CE-03BB4D220452}";

                public const string StGeorgeLandingPageConfirmationForm = "{AE12B4FB-2B59-48F2-8505-615A35D470B9}";
                public const string StGeorgeLandingPageConfirmationEmail = "{ADAE6003-A57B-493F-A2CE-46ED3AACF9B6}";

                public const string SavedSearchResultsEmail = "{EF30E20C-9480-4E50-A181-CD562A47BAAE}";
            }
        }

        public static class HomeviewsBanner
        {
            public const string Text = "HomeviewsBannerText";
            public const string Path = "HomeviewsBannerPath";
        }

        public static class OwnNew
        {
            public static class Settings
            {
                public const string IfaContactsPath = "IfaContactsPath";
                public const string Ifa = "IfaEmailTemplate";
                public const string User = "UserEmailTemplate";
                public const string FormPath = "OwnNewFormPath";
            }

            public static class Form
            {
                public const string ID = "{0A12EC0C-7BD8-4965-B098-D5144EA44E64}";
                public const string FormRenderingId = "0C389C2C-AFD0-4ADC-934D-1AB88E764338";

                public static class FieldNames
                {
                    public const string ClientEmail = "ClientEmail";
                    public const string CheckboxList = "CheckboxList";
                    public const string CurrentPageURL = "CurrentPageURL";
                    public const string ClientTelNo = "ClientTelNo";
                    public const string Fullname = "Fullname";
                }
            }

            public static class Tokens
            {
                public const string DevelopmentNameForThankYouMessage = "DevelopmentNameForThankYouMessage";
                public const string EmailAddress = "EmailAddress";
                public const string MarketingTrackingTokenStatic = "MarketingTrackingTokenStatic";
                public const string MarketingTrackingTokenDynamic = "MarketingTrackingTokenDynamic";
                public const string SignInLink = "SignInLink";

                public static class Ifa
                {
                    public const string IFAName = "IFAName";
                    public const string DevelopmentURL = "DevelopmentURL";
                }

                public static class User
                {

                    public static class HomeViews
                    {
                        public const string RatingText = "RatingText";
                        public const string StarRatingImg = "StarRatingImg";
                    }
                }
            }
        }

        public static class CountyPageFilterRequestParams
        {
            public static class Availability
            {
                public const string Name = "availability";
            }
            public static class Pricing
            {
                public const string Name = "pricing";
            }
            public static class Values
            {
                public const string On = "on";
            }
        }

        public static class DictionaryEntries
        {
            public static class CityHeader
            {
                public const string Default = "Houses in";
                public const string Key = "/DevelopmentListCityNamePrefix";
            }
        }       
    }
}