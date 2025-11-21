using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {

        public static class NavigationSettings
        {
            public static readonly ID ID = new ID("{D1E6F5F7-C198-411D-A3C5-E1990302E49E}");

            public static class Fields
            {
                public static readonly ID MenuTitle = new ID("{1D143F12-07DB-4633-AB06-54207E71D8E7}");
                public static readonly ID ToolTip = new ID("{EC092E51-8739-4936-9AC8-CE093897D045}");
                public static readonly ID LinkID = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID ImageID = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID SubmenuCardImage1 = new ID("{49CD4EFB-D341-4C19-B02D-610F1B8CFABF}");
                public static readonly ID SubmenuCardLink1 = new ID("{1D3BA1EB-F08E-4B6C-AB80-8F1429ED5EB2}");
                public static readonly ID SubmenuCardImage2 = new ID("{6A22DBC1-CFBF-4857-91B7-600038FB963A}");
                public static readonly ID SubmenuCardLink2 = new ID("{32801E9E-BFB7-4184-B0F9-139B0600FABE}");
                public static readonly ID SubmenuCardImage3 = new ID("{D98F5C28-E128-4724-84D1-3074E228A791}");
                public static readonly ID SubmenuCardLink3 = new ID("{464F8C14-B5FA-4232-8249-667FA04F94AF}");
                public static readonly ID PropertyPageSubMenuItemRI = new ID("{CD8AA161-D8FC-4486-932B-C2FCC9A1CFAD}");
            }
        }

        public static class SubmenuItemsTemplates
        {
            public static readonly ID LabelItemsTemplate = new ID("{4B7C123D-0D43-4B25-A51E-2EC4C38AB11B}");
            public static readonly ID LinkedMenuItemTemplate = new ID("{C3B8A5F2-8B6F-4467-9C7B-2BE72ED332A9}");
            public static readonly ID SimpleMenuItemTemplate = new ID("{4B7C123D-0D43-4B25-A51E-2EC4C38AB11B}");
        }

        public static class SimpleMenuItem
        {
            public static readonly ID ID = new ID("{4B7C123D-0D43-4B25-A51E-2EC4C38AB11B}");

            public static class Fields
            {
                public static readonly ID Label = new ID("{00CEF1EB-8658-41FD-A984-B08A91336C6C}");
            }
        }

        public static class LinkMenuItem
        {
            public static readonly ID ID = new ID("{C3B8A5F2-8B6F-4467-9C7B-2BE72ED332A9}");

            public static class Fields
            {
                public static readonly ID Label = new ID("{00CEF1EB-8658-41FD-A984-B08A91336C6C}");
                public static readonly ID LinkedMenuItem = new ID("{55DD626F-E037-4196-A309-B4C5ABBA588B}");
            }
        }
        public static class CallTracking
        {
            public static readonly ID ID = new ID("{2206A78B-F9F1-4716-81DB-C983A481BB29}");

            public static class Fields
            {
                public static readonly ID PhoneNumber = new ID("{4A5D0469-F1B2-49CF-BA38-B3E1A56FA96C}");
            }
        }
        public static class PageTemplatesIds
        {
            public static readonly ID RedirectPageTemplateID = new ID("{9642AF58-42BF-4E6D-95D8-B6AADC8D419E}");
            public static readonly ID BasePageTemplateID = new ID("{76FA0D8E-5E4B-4E77-B2FB-E134D6D09751}");
            public static readonly ID DevelopmentsProjects = new ID("{A0C54AED-9948-473D-B665-2491DADA89A1}");

            public static class Fields
            {
                public static readonly ID WhitelistIP = new ID("{21386046-F912-49A9-A688-FC649B65274A}");
                public static readonly ID WhitelistIPRegexRule = new ID("{B97B2835-659A-459B-A569-66ACC2BA2759}");
                public static readonly ID Public = new ID("{C346EF22-3766-4860-9E15-9651BC07B961}");
            }
        }

        public static class LogoItem
        {
            public static readonly ID ID = new ID("{55BA870A-FCD3-46D3-866C-1BA9610900AF}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID HoverImage = new ID("{E948F3F1-A04E-4BF1-9A04-3CC7DC79B1B5}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class FooterSettings
        {
            public static readonly ID ID = new ID("{87F0F8BA-9EAB-4DBB-B474-4FC9C2CDDD0B}");
            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID LinkItems = new ID("{558CF57B-F24C-4076-B4D7-59856E03E23D}");
                public static readonly ID LogoItems = new ID("{FFEE0E85-2465-409B-A826-0641012E0746}");
                public static readonly ID SocialItems = new ID("{1B213D6D-CD01-44B9-8E52-E4B08CE8C034}");
                public static readonly ID StraplineItems = new ID("{0589B216-8B92-44BE-AB11-AEC549C8EA2D}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID SearchResults = new ID("{030BB718-B783-41DD-9D4B-1828B79367F0}");
                public static readonly ID AriaLabel = new ID("{96B9CC56-4A09-4B92-9A87-07C95F02496E}");
                public static readonly ID HomeviewsFooterImage = new ID("{048AA802-70F6-4E5E-A052-A0B19D3B85C6}");
            }
        }

        public static class BaseTemplates
        {
            public static readonly ID Title = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
        }

        public static class Breadcrumbs
        {
            public static class Fields
            {
                public static readonly ID MenuTitle = new ID("{1D143F12-07DB-4633-AB06-54207E71D8E7}");
            }
        }

        public static class TopNavigationIcon
        {
            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Icon = new ID("{8ECD8DEB-3BA6-46B7-9BDB-6250D6CA7261}");
                public static readonly ID IconId = new ID("{B2AE17C8-EDA7-4E7B-872F-F89EBFD9022A}");
                public static readonly ID Title = new ID("{5CFC0C4B-39B8-42BF-97D8-2BE0FB9033DD}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID Label = new ID("{00CEF1EB-8658-41FD-A984-B08A91336C6C}");
            }
        }

        public static class TopNavigationProfileIcon
        {
            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Icon = new ID("{8ECD8DEB-3BA6-46B7-9BDB-6250D6CA7261}");
                public static readonly ID IconId = new ID("{B2AE17C8-EDA7-4E7B-872F-F89EBFD9022A}");
                public static readonly ID Title = new ID("{8C4ED250-D2C4-4F5B-8455-4897C5BA51D2}");
                public static readonly ID Label = new ID("{00CEF1EB-8658-41FD-A984-B08A91336C6C}");
                public static readonly ID DefaultLink = new ID("{D2B22229-39A5-42EA-BF99-3071B388C794}");
                public static readonly ID SecondaryLink = new ID("{F426CD74-1841-4E9C-A408-53ABB14F3C47}");
                public static readonly ID MhpSecondaryLink = new ID("{0C86F143-7DA5-4AD5-958E-AE8A02251BEA}");
            }
        }

        public static class DevelopmentLogo
        {
            public static class Fields
            {
                public static readonly ID MobileDevelopmentLogo = new ID("{F955761F-6471-46DB-AA90-7110355FAF7A}");
            }
        }

        public static class PhasePage
        {
            public static readonly ID ID = new ID("{37469EDA-3FB1-4500-B023-1E809E900E2B}");
        }

        public static class DynamicsData
        {
            public static class Development
            {
                public static readonly ID ID = Foundation.BaseTemplates.Templates.DynamicsData.Development.ID;

                public static class Fields
                {
                    public static readonly ID DevelopmentID = Foundation.BaseTemplates.Templates.DynamicsData.Development.Fields.DevelopmentID;
                    public static readonly ID DevelopmentMarketingName = Foundation.BaseTemplates.Templates.DynamicsData.Development.Fields.DevelopmentMarketingName;
                }
            }

            public static class Phase
            {
                public static readonly ID ID = new ID("{B84F509E-0CB6-468D-9F8F-37AF1CA0ED00}");

                public static class Fields
                {
                    public static readonly ID PhaseID = new ID("{CC25395B-F6C9-422F-A277-8E31E01D6A02}");
                    public static readonly ID DevelopmentID = new ID("{9D246A4C-9D99-4068-9BC0-621FE5BDCC53}");
                    public static readonly ID PhaseMarketingName = new ID("{664B1F0D-0BB2-4580-9599-6DD84EB6FCE9}");
                }
            }

            public static class Property
            {
                public static readonly ID ID = new ID("{22E4BFA4-C6E8-40F0-AC36-2CE86CF3B9CD}");

                public static class Fields
                {
                    public static readonly ID PhaseID = new ID("{CC25395B-F6C9-422F-A277-8E31E01D6A02}");
                    public static readonly ID PropertyID = new ID("{6640D6E5-2ED9-4D88-B948-0E12DAD91208}");
                }
            }
        }

        public static class Pages
        {
            public static class DevelopmentPage
            {
                public static readonly ID ID = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");

                public static class Fields
                {
                    public static readonly ID RelatedDevelopment = new ID("{D6CB8B6F-BE37-49A4-8512-C2515F5A8582}");
                    public static readonly ID Properties = new ID("{180711E8-A6F0-486F-90F1-C32FE3940E4C}");
                    public static readonly ID Completed = new ID("{37589CFF-C7BB-459C-AD03-332729BD55AA}");
                    public static readonly ID PreviewImage = new ID("{09BF848D-44E3-410C-A87D-F7CA0A46CB65}");
                    public static readonly ID Brand = new ID("{33454C21-BF80-4872-8BB3-D6E66FF8065B}");
                    public static readonly ID Address = new ID("{7C5E8148-B9F9-44BD-AF57-3AC1E072A809}");
                    public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                    public static readonly ID ShortDescription = new ID("{D042C6C9-5B42-45EB-9CE7-3AEE564FF5CE}");
                    public static readonly ID SmallImage = new ID("{6A2F2ECD-4E0D-487F-B273-E0BC9FD149F6}");
                    public static readonly ID Latitude = new ID("{7757E381-9FD7-4183-877A-F1BF34216369}");
                    public static readonly ID Longitude = new ID("{661A1757-573A-49BE-A1FC-1D5E68E9B3E3}");
                    public static readonly ID Icon = new ID("{FDA608C8-97AF-4ED5-8855-DD026A6DBCC2}");
                    public static readonly ID MarketingLatitude = new ID("{FE314D1E-1573-46FE-9C66-524A1718ED72}");
                    public static readonly ID MarketingLongitude = new ID("{E3400C2B-DD54-4EAB-BFB3-569BC3F0C2EA}");
                    public static readonly ID MarketingIcon = new ID("{BDCD4FE9-F72E-4D49-BBF8-530185EB49E2}");
                    public static readonly ID FindAddress = new ID("{0CD66299-F77E-46F8-8A00-24897CDFE816}");
                    public static readonly ID CallDescription = new ID("{1FB2B692-C14E-4820-8E61-EBB0EFA19131}");
                    public static readonly ID DevelopmentMarketingEmail = new ID("{FEDCCC74-DB31-418A-8F82-3612CABC34B0}");
                    public static readonly ID SetRequestCall = new ID("{84900594-C70D-41D5-932A-DD9D830A7F50}");
                    public static readonly ID SetRequestView = new ID("{F3670C28-70FE-40E3-BD6E-EAD972D7C98E}");
                    public static readonly ID SetRequestBrochure = new ID("{249392A0-986C-4DD8-9D6A-6CAC9A6BCFA1}");
                    public static readonly ID HeaderImage = new ID("{A6BB5A51-5331-4AA4-B636-103DDA617BE3}");
                }
            }

            public static class PhasePage
            {
                public static readonly ID ID = new ID("{37469EDA-3FB1-4500-B023-1E809E900E2B}");
                public static class Fields
                {
                    public static readonly ID Title = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                    public static readonly ID Image = new ID("{BC707252-A084-4C2B-AA78-140EFB5161A7}");
                    public static readonly ID ShortDescription = new ID("{D042C6C9-5B42-45EB-9CE7-3AEE564FF5CE}");
                    public static readonly ID Available = new ID("{AA337DD8-ACE1-4E62-97FF-D8C1074F36ED}");
                    public static readonly ID RelatedPhase = new ID("{80937534-9FD9-439A-87DF-D697178A5717}");
                    public static readonly ID Properties = new ID("{180711E8-A6F0-486F-90F1-C32FE3940E4C}");
                }
            }

            public static class PropertyPage
            {
                public static readonly ID ID = new ID("{ECE328B4-D2D9-4024-BF86-B64114B33566}");

                public static class Fields
                {
                    public static readonly ID EnergyEfficiencyRatingDescription = new ID("{34CCB93B-4C33-40DC-86CB-07777D8DB177}");
                }
            }
        }
        public static class NavigationSearchIcon
        {
            public static readonly ID ID = new ID("{48CF045E-089D-43A0-8198-26606EBCCC62}");

            public static class Fields
            {
                public static readonly ID PropertySearchIcon = new ID("{0960D84D-CE41-4EE5-B729-476D55C73038}");
            }
        }
    }
}