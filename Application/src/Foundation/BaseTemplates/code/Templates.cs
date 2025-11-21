using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BaseTemplates
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class Base
        {
            public static readonly ID SingleImage = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
            public static readonly ID RichText = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
            public static readonly ID SingleText = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
            public static readonly ID Label = new ID("{00CEF1EB-8658-41FD-A984-B08A91336C6C}");
            public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
            public static readonly ID DescriptionText = new ID("{D61C420D-C437-4473-8ED6-B3ED5B2C852F}");
            public static readonly ID ShortDescription = new ID("{D042C6C9-5B42-45EB-9CE7-3AEE564FF5CE}");
        }

        public static class MobileDevelopmentLogo
        {
            public static readonly ID ID = new ID("{F30F10D6-4061-4FFA-AD37-0425B151B236}");

            public static class Fields
            {
                public static readonly ID MobileDevelopmentLogo = new ID("{E27D1754-D2F0-44FF-A77B-440E4DA5DABC}");
            }
        }

        public static class Theme
        {
            public static readonly ID ID = new ID("{FAD375F8-97A5-4496-93B9-A2921F6E40BA}");

            public static class Fields
            {
                public static readonly ID Theme = new ID("{2E04219E-7B14-432C-BC41-701032A0E413}");
                public const string Theme_FieldName = "Theme";
            }
        }

        public static class Alignment
        {
            public static readonly ID ID = new ID("{2702322F-CCEC-41C3-8444-A6A237AD012C}");

            public static class Fields
            {
                public static readonly ID Alignment = new ID("{EFECF6D3-D2A2-487A-95DD-35F3D9CA7023}");
                public static readonly string Alignment_FieldName = "Alignment";
            }
        }

        public static class ItemsToBeDisplayedAndSlideby
        {
            public static readonly ID ID = new ID("{2AA74161-4E9C-4C8D-9EA3-32C18E79809A}");

            public static class Fields
            {
                public static readonly ID ItemsToBeDisplayed = new ID("{993BEE32-E3C0-49E9-ACC8-DD157D40AF65}");
                public static readonly string ItemsToBeDisplayed_FieldName = "Items To Be Displayed";
                public static readonly ID ItemsToBeSlideby = new ID("{05D25FCB-A9A7-4F73-9F12-FDD9B8A7B523}");
                public static readonly string ItemsToBeSlideby_FieldName = "Items To Be Slideby";
            }
        }

        public static class DisplaySizeSettings
        {
            public static class Fields
            {
                public static readonly ID Width = new ID("{BAC32FC2-7AE3-4680-B3A7-3DAE04C8E73C}");
                public static readonly string Width_FieldName = "Width";
                public static readonly ID Height = new ID("{F67088F0-4EEA-418F-8D6B-1049E15722D3}");
                public static readonly string Height_FieldName = "Height";
            }
        }

        public static class Zoomable
        {
            public static readonly ID ID = new ID("{707B3228-78E6-41F6-ABF4-E4CC0DE8E814}");

            public static class Fields
            {
                public static readonly ID ImageToBeZoomable = new ID("{4DB1AB28-7B01-4DF2-862E-0490C627D3CA}");
                public static readonly string ImageToBeZoomable_FieldName = "Image To Be Zoomable";
            }
        }

        public static class BackgroundAndTextColorSettings
        {
            public static readonly ID ID = new ID("{91F2ED9A-EC5F-4A0A-98F5-A3C6F7BC807F}");

            public static class Fields
            {
                public static readonly ID TabColor = new ID("{0A2BE429-BC90-44BD-A296-FB444D8EC2E3}");
                public static readonly string TabColor_FieldName = "Tab Color";
                public static readonly ID TextColor = new ID("{5CCACA1A-D968-435D-9FC6-5544B0508638}");
                public static readonly string TextColor_FieldName = "Text Color";
                public static readonly ID BackgroundColor = new ID("{2D3336EF-EF84-4A2F-BD5E-0A6EE61704A9}");
                public static readonly string BackgroundColor_FieldName = "Background Color";
            }
        }

        public static class ItemsPerPageTables
        {
            public static readonly ID ID = new ID("{B581ECC0-CA70-436D-A46E-4B4163891F09}");

            public static class Fields
            {
                public static readonly ID NoOfItemsPerPage = new ID("{42D5A9AE-D83C-4F4A-9948-B3A713B97900}");
                public static readonly string NoOfItemsPerPage_FieldName = "Number Of Items Per Page";
            }
        }

        public static class SubmenuSettings
        {
            public static readonly ID ID = new ID("{B9597702-F11E-4FC3-8298-1A1272EFB257}");

            public static class Fields
            {
                public static readonly ID LinkMenuItem = new ID("{2832529D-3990-4C8A-8ED8-7D67DA15916C}");
                public static readonly string LinkMenuItem_FieldName = "LinkMenuItem";
            }
        }

        public static class SubmenuItemsTemplates
        {
            public static readonly ID LabelItemsTemplate = new ID("{4B7C123D-0D43-4B25-A51E-2EC4C38AB11B}");
            public static readonly ID LinkedMenuItemTemplate = new ID("{C3B8A5F2-8B6F-4467-9C7B-2BE72ED332A9}");
        }

        public static class SimpleMenuItem
        {
            public static readonly ID ID = new ID("{4B7C123D-0D43-4B25-A51E-2EC4C38AB11B}");

            public static class Fields
            {
                public static readonly ID Label = new ID("{00CEF1EB-8658-41FD-A984-B08A91336C6C}");
            }
        }

        public static class ComponentType
        {
            public static readonly ID ID = new ID("{C0A47F73-068C-4035-B57B-5392E563B4C0}");

            public static class Fields
            {
                public static readonly ID ListTypeOfItems = new ID("{4E3832F5-4095-4113-B208-1BA9C24867E5}");
                public static readonly string ListTypeOfItems_FieldName = "List Type Of Items";
            }
        }

        public static class BaseEmailTemplate
        {
            public static readonly ID ID = new ID("{648A8D65-C810-4D18-8DAF-ED3CB04A96C0}");

            public static class Fields
            {
                public static readonly ID Subject = new ID("{EFC5284A-964C-4263-A524-BA6432660058}");
                public static readonly ID From = new ID("{C6C97A9B-EFBA-452A-B555-428D37835DD6}");
                public static readonly ID BodyRichText = new ID("{A52B2D20-6B6E-4963-A4A7-FC90A0DDE503}");
                public static readonly ID BodyText = new ID("{C5FC824D-2854-4681-9DD7-495354278F6D}");
            }
        }

        public static class SearchEngineOptimizationData
        {
            public static class Fields
            {
                public static readonly ID CustomBusinessSchema = new ID("{E5E0E263-AC59-493B-B388-29E1817C1BB7}");
                public static readonly ID UseDynamicCustomBusinessSchema = new ID("{68894497-540A-479C-BA10-2703E69AD02D}");
                public static readonly ID DyanamicSchemaType = new ID("{B2367162-FC37-4EF3-B1B3-413E1AFBFF23}");
                public static readonly ID BoilePlateSchema = new ID("{6A516CF5-4802-4B98-A502-E458127AD610}");
            }
        }

        public static class LayoutJs
        {
            public static readonly ID ID = new ID("{D05B38EF-0BC6-4392-B33F-FE13ED0BB5A8}");

            public static class Fields
            {
                public static readonly ID Js = new ID("{E46E5377-B3C6-46D5-A531-1ACDB0032DED}");
            }
        }

        public static class LayoutMhpJs
        {
            public static readonly ID ID = new ID("{40DA536B-D8F0-44AE-A4DB-F5C424681549}");

            public static class Fields
            {
                public static readonly ID Js = new ID("{655BBA42-43ED-488C-B15B-5F51A5F93181}");
            }
        }

        public static class LayoutCss
        {
            public static readonly ID ID = new ID("{41B4C093-A6BB-4839-9232-3A00D0904341}");

            public static class Fields
            {
                public static readonly ID Css = new ID("{B2166DC5-80B1-490E-96DC-69BFCECBE593}");
            }
        }

        public static class LayoutMhpCss
        {
            public static readonly ID ID = new ID("{C33B726D-782F-45D4-B9D3-F5963059600F}");

            public static class Fields
            {
                public static readonly ID Css = new ID("{701EC2AA-86A4-408A-B25D-491EF0194464}");
            }
        }

        public static class LayoutFavicon
        {
            public static readonly ID ID = new ID("{3D03A1ED-79CF-4B3F-B755-9D00D74C6F17}");

            public static class Fields
            {
                public static readonly ID Favicon = new ID("{D820AE65-F8AC-4A6E-801C-8C227F3E3703}");
            }
        }

        public static class Strapline
        {
            public static readonly ID ID = new ID("{ED065703-461B-4F9B-B9B5-FE30A04013E2}");
            public static class Fields
            {
                public static readonly ID Title = new ID("{94802EB2-09C8-4A70-AAF2-8D566A87D624}");
                public static readonly ID Text = new ID("{8A324240-A4F0-491F-9238-8080C1616E54}");
            }
        }

        public static class BaseTheme
        {
            public static class Fields
            {
                public static readonly ID Primary = new ID("{1DABBA0C-4368-434E-9248-4D9B343F0D45}");
                public static readonly ID Secondary = new ID("{527C41CE-EC34-4F2E-BF56-0D3BB6C6CCD6}");
                public static readonly ID Tertiary = new ID("{5768D3F2-DF0A-4532-9A19-0211AD71B77E}");                
            }
        }

        public static class BgWebsite
        {
            public static class Page
            {
                public static readonly ID ID = new ID("{344EAC5C-7435-4261-BB8B-641026FE792C}");
                public static class Fields
                {
                    public static readonly ID ShowPageDisclaimer = new ID("{CC14124B-F7AB-4E58-8E84-29BB5CD7E742}");
                    public static readonly ID PageDisclaimerHeader = new ID("{22B113A2-BDD0-46A6-BE56-02462C720CCB}");
                    public static readonly ID PageDisclaimer = new ID("{2C15E32E-C835-4ED9-8942-DF5DD33140BA}");
                }
            }

            public static class MainPage
            {
                public static readonly ID ID = new ID("{07419A67-D189-4180-A119-7750E50CFDA4}");
            }

            public static class BasePage
            {
                public static readonly ID ID = new ID("{76FA0D8E-5E4B-4E77-B2FB-E134D6D09751}");
            }
        }

        public static class Folders
        {
            public static readonly ID Folder = new ID("{A87A00B1-E6DB-45AB-8B54-636FEC3B5523}");
            public static readonly ID NewsYearFolder = new ID("{63E9F346-47CB-467A-8FC0-6D57B8EE6776}");
            public static readonly ID PropertiesFolder = new ID("{9B0351D5-7083-4A7C-AC52-E79D66AB2D73}");
            public static readonly ID ConstructionProgressArticleYearFolder = new ID("{00B0EF40-940B-4B4D-891C-5F7C040E5EA6}");
            public static readonly ID ConstructionProgressPhasesFolder = new ID("{3059235F-8C0C-46C7-830E-59E7027A6BA8}");
        }

        public static class SitecoreTemplates
        {
            public static readonly ID Bucket = new ID("{ADB6CA4F-03EF-4F47-B9AC-9CE2BA53FF97}");
        }
        public static class LayoutTheme
        {
            public static readonly ID TemplateId = new ID("{60615F8D-2C83-44A0-9705-676911530D9F}");
        }

        public static class MyHomePage
        {
            public static readonly ID ID = new ID("{F6331ACA-C068-4FCE-8C9B-A69DE3229D65}");
            public static class Fields
            {
                public static readonly ID HelpLink = new ID("{E3C598E1-2C3D-4C68-BE71-9C882FD71AE0}");
                public static readonly ID LanguageSwitcher = new ID("{68E426C6-F54D-46AE-BE65-192C4C42CC73}");
                public static readonly ID C360Available = new ID("{465C303F-40AD-4380-9DB9-0481118570F9}");
            }
        }

        public static class GroupWebsiteHomePage
        {
            public static class Fields
            {
                public static readonly ID DevelopmentsSearchResultsPage = new ID("{2D213E87-43BF-4136-91ED-1708B785FB6B}");
                public static readonly ID RedirectAfterSave = new ID("{9625FD49-6296-4AAC-8B8D-8A7BB8C7FCED}");
                public static readonly ID RedirectToSignIn = new ID("{997C9C7F-F0C1-4922-B4F4-5B6872D042F1}");
                public static readonly ID RedirectAfterSignIn = new ID("{05191630-54E5-409F-B92B-A4BFAD9E5925}");
                public static readonly ID MhpRedirectAfterSignIn = new ID("{FFD1C8F5-4F6C-4723-9973-439F4D5AB8A6}");
                public static readonly ID RedirectAfterSignUp = new ID("{50B23F9D-8D84-42C3-87DD-1689FBF38CD6}");
                public static readonly ID RedirectAfterLogout = new ID("{4B2E07A1-BAF4-4B89-9E61-69746388B38D}");
                public static readonly ID RedirectAfterChangingPassword = new ID("{6C098D38-E2B6-4A87-BCA1-8B8B1869A991}");
                public static readonly ID RedirectAfterAccessRestriction = new ID("{A795D240-1A1F-46DF-BE02-1BE47D94EE78}");
                public static readonly ID MhpRedirectAfterAccessRestriction = new ID("{72ABE33F-12BE-45FB-87A8-072932F6AD48}");
                public static readonly ID MyHome = new ID("{528753C3-E62C-4008-8D67-5D5FCBF8DA6B}");
            }
        }

        public static class DevelopmentLogo
        {
            public static class Fields
            {
                public static readonly ID DevelopmentLogo = new ID("{F955761F-6471-46DB-AA90-7110355FAF7A}");
            }
        }

        public static class DevelopmentsPages
        {
            public static class DevelopmentPage
            {
                public static readonly ID ID = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");
            }
        }

        public static class PropertyItem
        {
            public static readonly ID ID = new ID("{C052BC83-B5FE-40D6-B8A9-62411DD07EF1}");
        }

        #region MHP
        public static class MyHomePlusPages
        {
            public static readonly ID MyHomePlusDevelopmentsPage = new ID("{50CD7064-FE54-4162-BCE5-E2041436A140}");
            public static readonly ID MyHomePlusDevelopmentPage = new ID("{9CF396BB-0C31-4346-9C93-31FD327B2603}");
            public static readonly ID MyHomePlusGenericPage = new ID("{E154785F-8D22-4B98-B000-9F9B7B6D0138}");
            public static readonly ID MyHomePlusPropertyPage = new ID("{D4095036-62DD-4BDF-A986-A404FE276C3E}");
            public static readonly ID MyHomePlusPropertyDetailsPage = new ID("{F52C08F8-B31E-4760-99DD-11FA90F80CAC}");
            public static readonly ID MyHomePlusConstructionProgressPage = new ID("{A019991E-13CF-4711-A8B5-275FC8746B38}");
            public static readonly ID MyHomePlusConstructionProgressArticlePage = new ID("{30D69F35-B1A7-4A3F-BE60-B3391FB56A52}");
            public static readonly ID MyHomePlusMeetTheTeamPage = new ID("{EC78A6FC-5700-4156-981E-EA19971D0A34}");
            public static readonly ID MyHomePlusOptionsAndChoicesPage = new ID("{97BFB9FB-A880-4F64-B104-3BF8DCD32771}");
            public static readonly ID MyHomePlusUpgradesPage = new ID("{D0F2912B-31A9-40B8-BDC7-4E3BF09CB493}");
        }

        public static class MyHomePlusProperty
        {
            public static class Fields
            {
                public static readonly ID PlotCode = new ID("{4231C6AD-B2D2-43B8-B0A7-A501191D7FFA}");
                public static readonly ID SiteCode = new ID("{B2752B3F-04C1-44C4-B69F-990453185A01}");
                public static readonly ID MarketingNumber = new ID("{B00CE11D-DCE5-4BF8-9828-9A4AC6C80C0C}");
                public static readonly ID BrochureArticles = new ID("{428E85C0-8BDF-4A93-B230-D09F5C67B647}");
                public static readonly ID MarketingMediaCards = new ID("{123E96F7-3C3A-4F19-8ACA-3DB9D8ACA2A3}");
            }
        }

        public static class MyHomePlusDevelopmentPage
        {
            public static class Fields
            {
                public static readonly ID DynamicsDevelopmentFieldId = new ID("{0196540F-40A0-4085-BA62-175ACB085F7B}");
            }
        }

        #endregion
        #region MH

        public static class MyHomePages
        {
            public static readonly ID MyHomeSubPage = new ID("{C92F466A-E666-43A1-A980-8E206033B45D}");
            public static readonly ID SavedPropertiesPage = new ID("{3F141A0C-24B2-42E2-98E6-19ED4553B49C}");
            public static readonly ID SearchAndAlertsPage = new ID("{72B4E510-E68A-472C-97D6-9E2255C75F83}");
        }

        #endregion

            public static class SettingItemMultipleValues
        {
            public static class Fields
            {
                public static readonly ID SettingText = new ID("{786F95B3-6B67-4A17-BA0D-3CB0B6300EA6}");
                public static readonly ID SettingValue = new ID("{7168AD57-445B-4757-BCE8-ACD0A7EB647F}");
                public static readonly ID SettingSelected = new ID("{552EF612-74BB-476F-8C5B-053C13DA5F7F}");
            }
        }

        public static class ItemsPerPage
        {
            public static class Fields
            {
                public static readonly string NoOfItemPerPage_FieldName = "Number Of Items Per Page";
            }
        }

        public static class DynamicsData
        {
            public static class Development
            {
                public static readonly ID ID = new ID("{92088132-4C0A-4BC0-B4A4-57C4152CF879}");

                public static class Fields
                {
                    public static readonly ID DevelopmentID = new ID("{9D246A4C-9D99-4068-9BC0-621FE5BDCC53}");
                    public static readonly ID DevelopmentMarketingName = new ID("{EF80690F-3776-43ED-8749-2F84E0B7C1E8}");
                }
            }
        }

        public static class AnchorSettings
        {
            public static class Fields
            {
                public static readonly string AnchorId_FieldName = "Anchor Id";
                public static readonly ID AnchorId = new ID("{11EB7F56-9112-48BD-92CA-D7673ED54C58}");
            }
        }

        public static class Brand
        {
            public static readonly ID ID = new ID("{5DAE2EC4-9098-4EEA-8CB0-B72258EDEE9F}");

            public static class Fields
            {
                public static readonly ID Name = new ID("{D1B24250-40F7-49E9-BF2B-FDA2A0C386AE}");
                public static readonly ID Logo = new ID("{F21520E9-5686-47D6-A263-2B3CC348A555}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class Banner
        {
            public static readonly ID Visible = new ID("{A5AE711E-8579-4903-B9A5-C96D98FAD2EF}");

            public static class Contents
            {
                public static readonly ID CSS = new ID("{22F196B4-CD77-4440-81B7-23624CB89BE1}");
                public static readonly ID HTML = new ID("{98E311C0-2036-4335-B3D9-D3126078DF20}");
            }
        }

        public static class DynamicBusinessSchema
        {
            public static class Templates
            {
                public static readonly ID DevelopmentPage = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");
                public static readonly ID NewsPage = new ID("{346B0B29-2FA5-4B2F-8963-7EA1279FA2FD}");
                public static readonly ID InspirationPage = new ID("{6543E6EE-68BF-4BF7-9DC1-7D09C06E4D3B}");
                public static readonly ID InspirationArticle = new ID("{6557848E-7A5A-4A69-8EA9-C33D94120E5B}");
            }
        }

        public static class Disclaimer
        {
            public static class Fields
            {
                public static readonly ID Visible = new ID("{745A364A-89D8-4952-948B-A7AF0D803EAE}");
                public static readonly ID DisclaimerHeader = new ID("{DE1DE0B4-8D92-4330-A238-EE5F67171A9B}");
                public static readonly ID BespokeHTML = new ID("{72B78216-DF72-4AFB-B2FD-BD37A97AE7EF}");
                public static readonly ID GenericHTML = new ID("{1639C8AB-E174-4607-B546-AB22FC8761DE}");
            }
        }

        public static class HideCTA
        {
            public static class Fields
            {
                public static readonly ID HideCTAonDesktop = new ID("{AFF39702-BB16-4967-8615-FC86B34227E1}");
                public static readonly ID HideCTAonMobile = new ID("{B061026C-5C95-4AAD-A191-D2F54185F54A}");
            }
        }

        public static class ImageCarouselSettings
        {
            public static class Fields
            {
                public static readonly ID HideImageCarouselControls = new ID("{15B4A165-8C01-41EE-9ACE-B999C155228F}");
                public static readonly string HideImageCarouselControlsFieldName = "Use gallery mode";
                public static readonly ID ImageCarouselScrollingInterval = new ID("{54B00EBE-1EDB-45CA-9D8B-B5EDAB989B31}");
                public static readonly string ImageCarouselScrollingIntervalFieldName = "Image Carousel Transition Interval";
            }
        }

        public static class HeaderCSSMainPage
        {
            public static class Fields
            {
                public static readonly ID HeaderCSS = new ID("{668BB0C5-3309-4D50-94E1-ABD9647793C0}");
            }
        }


        public static class AzureSearchIndexingData
        {
            public static class Fields
            {
                public static readonly ID IncludeInSearchResultsAndSitemap = new ID("{55FC026E-8F0C-4974-84ED-125B9FAA54CC}");
            }
        }

        public static class ColumnCount
        {
            public static readonly ID ColumnCountParent = new ID("{EFF813FE-F2BD-4CE5-82B4-80670AF33591}");

            public static class Fields
            {
                public static readonly ID ColumnCountDropList = new ID("{063F2E85-76FA-4306-A3D9-A8FD44BB61FE}");
                public static readonly string ColumnCountDropListFieldName = "Column Count";
            }
        }

        public struct GroupWebSiteItem
        {
            public static readonly ID ID = new ID("{9441A0B5-58AC-484F-9781-B9C385F26080}");
            public struct Fields
            {
                public static readonly ID PropertyTableLinkColor = new ID("{F8DA2F2A-2E03-41B0-BBE1-AB51FBC17BDF}");

            }
        }
    }
}
