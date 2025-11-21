using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class ComponentType
        {
            public static readonly ID ID = new ID("{C0A47F73-068C-4035-B57B-5392E563B4C0}");

            public static class Fields
            {
                public static readonly ID TypeOfItems = new ID("{4E3832F5-4095-4113-B208-1BA9C24867E5}");
                public static readonly string TypeOfItems_FieldName = "Type Of Items";
            }
        }

        public static class Status
        {
            public static readonly ID Item = new ID("{E4BEE86C-465E-455B-8825-58CA58B1CEF7}");

            public static class Fields
            {
                public static readonly ID Value = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
            }
        }

        public static class Pages
        {
            public static class DevelopmentCountyPage
            {
                public static readonly ID ID = new ID("{3E5944D8-921E-4A53-AD96-8664D5EDB525}");

                public static class Fields
                {
                    public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                }
            }

            public static class DevelopmentCityPage
            {
                public static readonly ID ID = new ID("{7C9A78B1-C65D-44AC-A024-42758F997313}");

                public static class Fields
                {
                    public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                }
            }

            public static class DevelopmentsPage
            {
                public static readonly ID ID = new ID("{5BD144EE-8D00-45E7-831C-9EF221986AC6}");

                public static class Fields
                {
                    public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                }
            }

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
                    public static readonly ID SiteCode = new ID("{E88EB565-FA67-4C98-B5FD-56FE73B04CF6}");
                    public static readonly ID PlotCode = new ID("{93C75C5C-28D7-4FB6-AE86-A1941FF7322B}");
                }
            }

            public static class DevelopmentLandingPage
            {
                public static readonly ID ID = new ID("{63FD6B81-A899-48D6-970D-21E5173A6271}");
            }

            public static class CommercialUnitPage
            {
                public static readonly ID ID = new ID("{79BAC52C-EE0E-49F8-9563-527201E66D37}");

                public static class Fields
                {
                    public static readonly ID PreviewImage = new ID("{09BF848D-44E3-410C-A87D-F7CA0A46CB65}");
                    public static readonly ID Brand = new ID("{33454C21-BF80-4872-8BB3-D6E66FF8065B}");
                    public static readonly ID Address = new ID("{7C5E8148-B9F9-44BD-AF57-3AC1E072A809}");
                    public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                    public static readonly ID ShortDescription = new ID("{D042C6C9-5B42-45EB-9CE7-3AEE564FF5CE}");
                    public static readonly ID AvailableUnits = new ID("{CC9A4125-197B-49A0-8DE4-724E0EDC9942}");
                }
            }

            public static class OtherDevelopmentsProjects
            {
                public static readonly ID ID = new ID("{A0C54AED-9948-473D-B665-2491DADA89A1}");
            }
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
                    public static readonly ID DevelopmentID = new ID("{9D246A4C-9D99-4068-9BC0-621FE5BDCC53}");
                    public static readonly ID PropertyID = new ID("{6640D6E5-2ED9-4D88-B948-0E12DAD91208}");
                    public static readonly ID Number = new ID("{4A1F7C43-C86B-4CA9-9774-37C62E708D4F}");
                    public static readonly ID NoOfBedrooms = new ID("{7C3EDBC4-89BE-4A63-92AD-D0916D220754}");
                    public static readonly ID Price = new ID("{F1446B1C-FBE9-4E63-A275-EE3F41C256B3}");
                    public static readonly ID Type = new ID("{0272A396-83D0-4E18-9308-CCD5787D6B70}");
                    public static readonly ID Style = new ID("{F22ED8D1-B903-4ECF-A45B-380ABD833C77}");
                    public static readonly ID EstimatedCompletion = new ID("{67A42207-2EE3-4851-BE35-9A5B604C7DEB}");
                    public static readonly ID EstimatedCompletionFrom = new ID("{F6F35438-6523-435B-8FF2-9CB64145E2AE}");
                    public static readonly ID SquareFootage = new ID("{A08EDE87-6ADB-4D9B-9786-CE39BE75174A}");
                    public static readonly ID Status = new ID("{9F485BFD-8839-434A-8007-1DC4C60671E9}");
                    public static readonly ID ReleaseToInternet = new ID("{E16B95AD-3B17-4BCF-9C7C-DDE35A8FEE42}");
                    public static readonly ID ReleaseToInternetDate = new ID("{89743941-5A1D-4F93-9A4F-2B39A9D12A0C}");
                    public static readonly ID Floor = new ID("{DEF547B2-35C5-40F1-BE07-881EB4A8F168}");
                    public static readonly ID ReleaseStartDate = new ID("{C2171DA9-414E-434D-8D6A-D1F0B1DEBF66}");
                    public static readonly ID ReleaseEndDate = new ID("{EAC80ECD-BD10-40F9-9025-0F5B68CB9B98}");
                    public static readonly ID ShowPrice = new ID("{55E161EE-F07B-47D8-9818-D3507874C45F}");
                    public static readonly ID SiteCode = new ID("{E88EB565-FA67-4C98-B5FD-56FE73B04CF6}");
                    public static readonly ID PlotCode = new ID("{93C75C5C-28D7-4FB6-AE86-A1941FF7322B}");
                }

                public static class TradingStandardsFields
                {
                    public static readonly ID PropertyECT = new ID("{EFACC132-B49E-4BB6-B100-6D54D0D61C67}");
                    public static readonly ID PropertyPotentialECT = new ID("{5F9B6545-B056-46A7-BA6D-D0B9579EE569}");
                    public static readonly ID EnergyEfficiencyRating = new ID("{EFACC132-B49E-4BB6-B100-6D54D0D61C67}");
                    public static readonly ID GroundRent = new ID("{C7AB4F79-FB36-447B-B229-FA109FC34B6A}");
                    public static readonly ID ServiceChargeRate = new ID("{40CAF5F8-1452-432F-B81E-5CC667800390}");
                    public static readonly ID ServiceChargeTotalAmount = new ID("{E4EF239E-4148-425D-A130-2590EC803BEF}");
                    public static readonly ID LeaseLength = new ID("{9A89EE3A-822F-4C63-BAC8-AEF50580AF36}");
                    public static readonly ID ShareBeingSold = new ID("{30ECFE5A-EEFF-4DE2-8848-53D2CE569220}");
                }
            }

            public static class CollectionMap
            {
                public static readonly ID ID = new ID("{77C1E747-B1D9-4F0D-BA0B-F398577B7BB5}");

                public static class Fields
                {
                    public static readonly ID CollectionPropertyMapID = new ID("{E75CB36C-5DDE-4E78-A573-5C75179776A0}");
                    public static readonly ID PropertyID = new ID("{6640D6E5-2ED9-4D88-B948-0E12DAD91208}");
                    public static readonly ID CollectionID = new ID("{1D6B01CD-4C84-4580-9FB9-3AE59E1CD260}");
                }
            }
        }

        public static class PropertyDescriptionConfiguration
        {
            public static readonly ID ID = new ID("{CE0CD58E-336A-412D-80EE-72EAEA5ABD1F}");

            public static class Fields
            {
                public static readonly ID PropertyCode = new ID("{0C6E4213-9007-4353-BC96-F7921920DEFD}");
                public static readonly ID CustomDescription = Foundation.BaseTemplates.Templates.Base.RichText;
                public static readonly ID ShowDynamicsBasedDescription = new ID("{C8419F46-92FE-4CA6-80F6-A46766041DEC}");
                public static readonly ID ShowLeftSideDescription = new ID("{2F7FCB3F-311C-4D24-9447-69C7D1E43598}");
            }
        }

        public static class PlotcodeFeatureArticle
        {
            public static readonly ID ID = new ID("{D21A8FD9-F7CC-465E-81AE-3C65EBC29838}");

            public static class Fields
            {
                public static readonly ID PropertyCode = new ID("{A23C11E5-2A02-4AFD-A4BB-2C9E4A683C04}");
                public static readonly ID Heading = new ID("{F2838D57-95E0-446B-9748-2DEA3D5121EF}");
                public static readonly ID ArticleText = new ID("{FCA0E8F3-9174-4801-892D-77B2C539D153}");
                public static readonly ID DisplayMediaRight = new ID("{99C904E8-2F83-4DA7-B0D9-54516319F620}");
                public static readonly ID ArticleImage = new ID("{C7D5AB9E-75FE-4DDF-9A8F-4A6E30373B04}");
                public static readonly ID Media = new ID("{75CFF88B-9456-4CB8-8739-3119807130D1}");
                public static readonly ID Thumbnail = new ID("{69E0F6C4-DC6C-442E-A0EA-2C2CDCB37CA0}");
                public static readonly ID VideoSubtitle = new ID("{24D635F3-5415-454C-BD2A-EB639DCCB9C6}");
            }
        }

        public static class DescriptionPatternLabel
        {
            public static readonly ID ID = new ID("{A3D9FC44-5E16-414B-8D7C-90C38E1BCEBD}");

            public static class Fields
            {
                public static readonly ID FieldName = new ID("{88CED321-808D-433A-B389-AF140FBBEB4B}");
                public static readonly ID LabelSingular = new ID("{16A3D946-464B-45FB-91BF-7E1DDF0D42F3}");
                public static readonly ID LabelPlural = new ID("{7B058413-6516-4146-94C4-E97C2BBBAE0E}");
                public static readonly ID HasOrdinalIndicator = new ID("{0AF19AA0-FFC0-47F7-871F-1ACF8E02C875}");
            }
        }

        public static class Category
        {
            public static readonly ID ID = new ID("{E4BEE86C-465E-455B-8825-58CA58B1CEF7}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
            }
        }

        public static class SubCategory
        {
            public static readonly ID ID = new ID("{D8E11F94-A14F-44E1-9FD8-EABCD6F29279}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            }
        }

        public static class LocalAreaItem
        {
            public static readonly ID ID = new ID("{9FED4FEB-79C7-46FD-9580-6E33EBE7DC75}");

            public static class Fields
            {
                public static readonly ID Name = new ID("{17F80C10-252A-4BDF-97FD-DCBC79002B2D}");
                public static readonly ID Address = new ID("{737AEDA3-9771-41B1-A31D-26693C1ABF8C}");
                public static readonly ID PostCode = new ID("{37A7D26B-A910-4AF5-A421-6BE6E2E0D861}");
                public static readonly ID Longitude = new ID("{64EAF993-8FA0-4E3E-80A1-E7177DB54348}");
                public static readonly ID Latitude = new ID("{10B93413-CCCB-4E03-8278-4A6250257C4C}");
                public static readonly ID Category = new ID("{5C887A84-9F79-49CD-83F5-37173A7319C2}");
                public static readonly ID SubCategory = new ID("{363FD4F6-AAEF-41B7-88D6-ED8D14037017}");
            }
        }

        public static class LayoutTheme
        {
            public static readonly ID ID = new ID("{60615F8D-2C83-44A0-9705-676911530D9F}");

            public static class Fields
            {
                public static class LocalArea
                {
                    public static readonly ID MaxPins = new ID("{3B26AF8C-92AA-4D4D-A13B-B749C8719E76}");
                }
            }
        }

        public static class LocalAreas
        {
            public static readonly ID ID = new ID("{51A37C32-CDD4-473B-88C4-E3BC17A021F5}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID List = new ID("{8E6C8B93-5154-4F40-978E-535B9793F1F2}");
                public static readonly ID ZoomLevel = new ID("{4E218D82-0565-4088-9E72-8512C1D034AF}");
            }
        }

        public static class AvailableUnitsContainer
        {
            public static readonly ID ID = new ID("{C90C0A1E-3061-4BB9-8519-2B1DB179A8A5}");
        }

        public static class AvailableUnitsItem
        {
            public static readonly ID ID = new ID("{06415287-5A2F-41D5-AF3D-6A8B4804363C}");

            public static class Fields
            {
                public static readonly ID Block = new ID("{E6B53467-A03F-4FFF-9027-21BA01D509A2}");
                public static readonly ID Unit = new ID("{6919CAF0-451F-4E71-831C-67D5E6CCEB1C}");
                public static readonly ID Status = new ID("{970BD76E-6BC5-4FE1-B74D-301889895252}");
                public static readonly ID Type = new ID("{8B3B69C7-5120-4F8A-B9EF-98E9FE958441}");
                public static readonly ID Occupiers = new ID("{4D67B33C-E86C-4D98-93F1-318E427EFD9D}");
                public static readonly ID Sq_ft = new ID("{B49F7B17-CD97-41A4-8136-AD3C0CBF56EE}");
            }
        }

        public static class AvailableUnitsTypeItem
        {
            public static readonly ID ID = new ID("{4F76FFB8-8A97-4A08-A78D-481FC3A2CD03}");

            public static class Fields
            {
                public static readonly ID Key = new ID("{F49459F7-EB83-4100-8875-5AC9A46F2798}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            }
        }

        public static class AvailableUnitsOccupiersItem
        {
            public static readonly ID ID = new ID("{FA533458-8BD3-464A-A8BB-62FF9F6FE5C9}");

            public static class Fields
            {
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            }
        }

        public static class AvailableUnitsKeyItem
        {
            public static readonly ID ID = new ID("{BCFACAAE-1531-41C8-B8D7-836BF992596B}");

            public static class Fields
            {
                public static readonly ID Color = new ID("{5CCACA1A-D968-435D-9FC6-5544B0508638}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            }
        }

        public static class AvailableUnitsStatusItem
        {
            public static readonly ID ID = new ID("{E4BEE86C-465E-455B-8825-58CA58B1CEF7}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
            }
        }

        public static class PreloadDevelopments
        {
            public static class PreloadCount
            {
                public static readonly ID ID = new ID("{B340A7BE-DB4A-40B2-B34E-9FA55623A604}");

                public static class Fields
                {
                    public static readonly ID PreloadDevelopmentsCountValue = new ID("{66EDD00B-B1EB-4DAA-B288-5E0CA1643018}");
                }
            }

            public static class PreloadHTMLSections
            {
                public static class CitySectionTitleHTML
                {
                    public static readonly ID ID = new ID("{7A8045B0-E0C2-4275-9359-02D7383A74DC}");

                    public static class Fields
                    {
                        public static readonly ID htmlTemplateMarkup = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                    }
                }

                public static class CTAButtonViewPropertiesHTML
                {
                    public static readonly ID ID = new ID("{8C445646-9429-4213-ADED-135902DA8451}");

                    public static class Fields
                    {
                        public static readonly ID htmlTemplateMarkup = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                    }
                }

                public static class PropertyTableWrapperHTML
                {
                    public static readonly ID ID = new ID("{7E73D63E-0D5D-4877-B0C8-4D0DBF9B66E7}");

                    public static class Fields
                    {
                        public static readonly ID htmlTemplateMarkup = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                    }
                }

                public static class CommercialBlockHTML
                {
                    public static readonly ID ID = new ID("{AA9B17B5-96AA-4ABB-8778-F9BCFCBADB05}");

                    public static class Fields
                    {
                        public static readonly ID htmlTemplateMarkup = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                    }
                }

                public static class DevelopmentBlockHTML
                {
                    public static readonly ID ID = new ID("{BF5B6211-144A-4EBE-AD4B-719626115598}");

                    public static class Fields
                    {
                        public static readonly ID htmlTemplateMarkup = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                    }
                }

                public static class CompletedDevelopmentBlockHTML
                {
                    public static readonly ID ID = new ID("{89F91B1F-B37B-4992-87AC-75564F8C44DD}");

                    public static class Fields
                    {
                        public static readonly ID htmlTemplateMarkup = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                    }
                }
            }
        }

        public static class ItemsPerPage
        {
            public static readonly ID ID = new ID("{6020E878-9CE0-42C9-A6F8-0255931F7731}");

            public static class Fields
            {
                public static readonly ID NoOfItemPerPage = new ID("{CD0EED71-05D9-4C30-9781-210060C64AB5}");
                public static readonly string NoOfItemPerPage_FieldName = "Number Of Items Per Page";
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

        public static class QuickAccessMenu
        {
            public static readonly ID ID = new ID("{D8B78337-F41B-452C-AD4C-B87ACD60964B}");

            public static class Fields
            {
                public static readonly ID DesktopItems = new ID("{E017AE9F-F020-414C-8248-E54B43471420}");
                public static readonly ID MobileItems = new ID("{B84F1112-9ABE-4C79-832E-3390B523F39F}");
            }
        }

        public static class DesktopQuickAccessMenuItem
        {
            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID ButtonType = new ID("{46754001-3B72-468A-916C-8D41AB481499}");
                public static readonly ID ButtonValue = new ID("{1DCC1AD0-8A31-4408-8DD7-C07D4CE477AD}");
            }
        }

        public static class MobileQuickAccessMenuItem
        {
            public static class Fields
            {
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID Type = new ID("{DD4F8F6E-FCDF-46B9-87AD-F080F7B2CCD2}");
                public static readonly ID DisplayName = new ID("{372174F4-B96C-4720-A02A-8D51865C8CAB}");
                public static readonly ID ButtonType = new ID("{E4B3C051-B6E0-4EAC-82B4-3E5AE5B15B15}");
                public static readonly ID ButtonValue = new ID("{98F418FA-8B58-4F94-8681-650F57ECF9A2}");
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
            }
        }

        public static class ColorSettingsParameterRendering
        {
            public static readonly ID ID = new ID("{A4777AD8-3963-49DF-8ACE-305EBC93BDF5}");

            public static class Fields
            {
                public static readonly ID PrimaryColor = new ID("{32A51DB4-0A2E-432D-8927-83D3D62F3A77}");
                public static readonly string PrimaryColor_FieldName = "Primary Color";
                public static readonly ID SecondaryColor = new ID("{90D5D711-796E-4B19-8633-D6DB56D0F0E6}");
                public static readonly string SecondaryColor_FieldName = "Secondary Color";
            }
        }

        public static class DevelopmentDescriptionItem
        {
            public static readonly ID ID = new ID("{3F56A4B3-EFD1-4FF6-83F2-4F1C196D5DC7}");

            public static class Fields
            {
                public static readonly ID DevelopmentDescriptionLeftSideContent = new ID("{022E93F4-7B00-40CD-9F3C-02C1C79872DA}");
                public static readonly ID DevelopmentDescriptionRightSideContent = new ID("{1422BDB7-5A9C-4018-AA06-7B6EA9A2A2F0}");
                public static readonly ID DevelopmentDescritionAncor = new ID("{975D63A1-F99E-4EDE-AEBF-050909C5B3C3}");
            }
        }

        public static class DevelopmentsSearchBar
        {
            public static readonly ID ID = new ID("{C13A8722-A388-4F54-A0B1-B550BF406B8B}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID SearchResultsPage = new ID("{25254B4B-D7AB-4403-82D1-3C79AEA0003A}");
            }
        }

        public static class SearchBarFilterSettings
        {
            public static class Fields
            {
                public static readonly ID SettingText = Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText;
                public static readonly ID SettingValue = Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue;
                public static readonly ID SettingSelected = Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingSelected;
            }
        }

        public static class SearchResultsPin
        {
            public static class Fields
            {
                public static readonly ID NormalPinImage = new ID("{7F2C0E08-6E91-4D4F-8034-8F0CE1435A89}");
                public static readonly ID HoverPinImage = new ID("{20D7EEBA-BA24-4119-ACF5-8AC525F74715}");
            }
        }

        public static class SearchResultsPage
        {
            public static readonly ID ID = new ID("{6EDC704F-F114-433E-BB18-B24E6222DB2C}");

            public static class Fields
            {
                public static readonly ID NoResultsTitle = new ID("{0BE799C2-BFC0-4462-96C2-508534C89760}");
                public static readonly ID NoResultsTextContent = new ID("{48500D02-2A8B-474D-B301-6CAFF2AFF768}");
            }
        }

        public static class DevelopmentLogo
        {
            public static class Fields
            {
                public static readonly ID DevelopmentLogo = new ID("{F955761F-6471-46DB-AA90-7110355FAF7A}");
                public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
            }
        }

        public static class RelatedDevelopments
        {
            public static readonly ID ID = new ID("{7465F5AD-929D-4836-B7C9-89AE379117AD}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
            }
        }

        public static class RecentlyViewedDevelopments
        {
            public static readonly ID ID = new ID("{5A46B141-9C13-4369-AC9C-C5A083834787}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
            }
        }

        public static class ImageCarousel
        {
            public static readonly ID ID = new ID("{64CDF156-2DCA-49BA-9017-7B58A07B0361}");

            public static class Fields
            {
                public static readonly ID ImageItems = new ID("{84D862A9-4237-4992-97FB-23AC21788009}");
            }
        }

        public static class ImageCarouselSlide
        {
            public static readonly ID ID = new ID("{89398406-A647-4675-A6B6-23CA93D3379A}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
            }
        }

        public static class Video
        {
            public static readonly ID ID = new ID("{C8D9B9C6-796D-4473-983D-39730D6399B2}");

            public static class Fields
            {
                public static readonly ID Thumbnail = new ID("{69E0F6C4-DC6C-442E-A0EA-2C2CDCB37CA0}");
                public static readonly ID VideoItem = new ID("{75CFF88B-9456-4CB8-8739-3119807130D1}");
                public static readonly ID VideoSubtitle = new ID("{24D635F3-5415-454C-BD2A-EB639DCCB9C6}");
            }

            public static class VideoControlFields
            {
                public static readonly ID AriaLabel = new ID("{324C273D-9DAD-49A4-8A66-B33D209EC380}");
                public static readonly ID Overlay = new ID("{45D70252-9BCA-4B87-86CC-AB38E5BFFFDD}");
                public static readonly ID Autoplay = new ID("{3B85894F-FB29-4DB2-9A29-BC93167BBEB7}");
                public static readonly ID Controls = new ID("{3B0F4AB2-4690-4290-AD92-3AC8C9AD86CF}");
                public static readonly ID DisablePictureInPicture = new ID("{000F65DC-C6C3-46EB-B481-8DD9F2358695}");
                public static readonly ID Loop = new ID("{7A18B099-DDC4-4C2B-833B-9029422FD4D0}");
                public static readonly ID Muted = new ID("{2C6CD0C4-C5B5-4F81-BE89-689EC391AA39}");
                public static readonly ID PlaysInline = new ID("{B74B911E-214A-4780-8D58-83AFC955085F}");
                public static readonly ID Preload = new ID("{B80943F5-37B9-4BBE-91DF-802A862404BA}");
                public static readonly ID DisplayFallbackMessage = new ID("{31A61B42-B996-4B8A-BAC3-8FD6049E599F}");
                public static readonly ID FullViewVideo = new ID("{3066CB5A-3658-42E1-8C95-1B488625ACB1}");
            }
        }

        public static class PropertyEnergyEfficiencyBand
        {
            public static readonly ID ID = new ID("{50C00E45-6994-41DE-9EA4-78948B7AF33D}");

            public static class Fields
            {
                public static readonly ID Band = new ID("{3ABF71A3-092D-4A4A-94F2-275112846AF5}");
                public static readonly ID InferiorLimit = new ID("{05BC4154-52AC-479E-86A6-A8252F04250D}");
                public static readonly ID SuperiorLimit = new ID("{BD96CBBD-6315-4A97-9731-1AFDE50FFE8A}");
                public static readonly ID Color = new ID("{07D1D4DB-5A97-4C26-AC96-5EA7F0D5468E}");
            }
        }

        public static class RegisterInterestContainer
        {
            public static readonly ID ID = new ID("{9FC9A2B4-581A-4F97-9884-CF69A8A1E6D2}");

            public static class Fields
            {
                public static readonly ID ComponentTitle = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
            }
        }

        public static class FindCallShare
        {
            public static readonly ID ID = new ID("{76287CB3-4D81-459B-BB50-5A9F722E39E6}");

            public static class Find
            {
                public static class Fields
                {
                    public static readonly ID Image = new ID("{01CBA0CE-39C7-4151-ADE2-D38CC8B30A40}");
                    public static readonly ID Name = new ID("{966322A0-CB0F-426F-83C9-7A2046AC246C}");
                }
            }

            public static class Call
            {
                public static class Fields
                {
                    public static readonly ID Image = new ID("{9C5F9F48-55B3-4646-B049-C37B4B1AA89D}");
                    public static readonly ID Name = new ID("{08D601BC-0610-405A-82BF-E529621EADB0}");
                }
            }

            public static class Share
            {
                public static class Fields
                {
                    public static readonly ID Image = new ID("{23BE740E-BA3E-48F0-B60D-D4EF766667D2}");
                    public static readonly ID Name = new ID("{ED136244-9040-4813-A738-40170BC3A3E2}");
                }
            }
        }

        public static class PropertyFloorPlan
        {
            public static readonly ID ID = new ID("{7F4C2821-95C6-4515-B143-869C808A203B}");

        }

        public static class HighlightsDevelopments
        {
            public static readonly ID ID = new ID("{BAD5B6C7-630F-4493-AF98-ED2EB3922074}");

            public static class Fields
            {
                public static readonly ID DevelopmentsList = new ID("{F01E3643-2329-4461-B0DD-19D6E5354110}");
            }
        }

        public static class RegisterInterestFormEmailTemplate
        {
            public static readonly ID ID = new ID("{F7010D47-89CA-47CB-8839-E00853E5F1F9}");

            public static class Fields
            {
                public static readonly ID Subject = new ID("{EFC5284A-964C-4263-A524-BA6432660058}");
                public static readonly ID From = new ID("{C6C97A9B-EFBA-452A-B555-428D37835DD6}");
                public static readonly ID BodyRichText = new ID("{A52B2D20-6B6E-4963-A4A7-FC90A0DDE503}");
                public static readonly ID BodyText = new ID("{C5FC824D-2854-4681-9DD7-495354278F6D}");
                public static readonly ID TheCustomerDidNotOrderBrochure = new ID("{62F1E64E-132A-46CD-BD00-E760D296E7C7}");
                public static readonly ID NoTrackingDetails = new ID("{83C5419E-F840-4A2D-BEDC-C6E7D1404E63}");
                public static readonly ID OptionNotSelected = new ID("{386FF8D3-9907-4D7D-970E-525A1CA42A1D}");
                public static readonly ID PersonCommented = new ID("{5E3AC0CD-0A11-4417-A74B-2292108480AD}");
                public static readonly ID NoRecommnedAFriendEmail = new ID("{3B328B4E-A2C6-4372-9205-390B054AA8F5}");
                public static readonly ID ViewingTimeOfDayTitle = new ID("{DBAB020C-ED49-4E7D-B7DB-879B1C74E1E5}");
                public static readonly ID BestTimeToCallTitle = new ID("{8CBE98B8-D00A-4D58-94D5-E70B4965D8C3}");
            }
        }

        public static class DynamicsErrorTemplate
        {
            public static readonly ID ID = new ID("{F7010D47-89CA-47CB-8839-E00853E5F1F9}");

            public static class Fields
            {
                public static readonly ID Subject = new ID("{EFC5284A-964C-4263-A524-BA6432660058}");
                public static readonly ID From = new ID("{C6C97A9B-EFBA-452A-B555-428D37835DD6}");
                public static readonly ID To = new ID("{D87176CE-E398-426F-B2A5-C87CAA23AC61}");
                public static readonly ID BodyRichText = new ID("{A52B2D20-6B6E-4963-A4A7-FC90A0DDE503}");
                public static readonly ID BodyText = new ID("{C5FC824D-2854-4681-9DD7-495354278F6D}");
                public static readonly ID TheCustomerDidNotOrderBrochure = new ID("{057E1BD6-6553-4205-8702-F8EBAAD46CDE}");
                public static readonly ID NoTrackingDetails = new ID("{E20A35DE-DE31-468B-A000-3AA050D0AD58}");
                public static readonly ID OptionNotSelected = new ID("{581A53A7-F396-4794-B291-9E37D6C7E8C1}");
                public static readonly ID PersonCommented = new ID("{07E0929D-9256-4D20-AB9E-636A49ECB7E1}");
                public static readonly ID NoRecommnedAFriendEmail = new ID("{AF9F0631-E068-4F57-8A67-EC50CBC3D22A}");
            }
        }

        public static class PortfolioRequestFormEmailTemplate
        {
            public static readonly ID ID = new ID("{F7010D47-89CA-47CB-8839-E00853E5F1F9}");

            public static class Fields
            {
                public static readonly ID Subject = new ID("{EFC5284A-964C-4263-A524-BA6432660058}");
                public static readonly ID From = new ID("{C6C97A9B-EFBA-452A-B555-428D37835DD6}");
                public static readonly ID BodyRichText = new ID("{A52B2D20-6B6E-4963-A4A7-FC90A0DDE503}");
                public static readonly ID BodyText = new ID("{C5FC824D-2854-4681-9DD7-495354278F6D}");
                public static readonly ID BCC = new ID("{F65CF754-F7E1-44B8-A01D-1473AF149C30}");
                public static readonly ID To = new ID("{FBB26870-40C2-41E8-8DA9-5AFB88FDA868}");
                public static readonly ID NoTrackingDetails = new ID("{E6556784-C0D7-4CD9-9348-FB1FD77995A5}");
                public static readonly ID DevId = new ID("{B254D769-0DC9-458C-BC2C-7BF78F7D12B4}");
                public static readonly ID DefaultEmailTo = new ID("{0BA9546B-C737-47B1-9D13-F7CB5DDDE654}");
            }
        }

        public static class RegisterInterestUserFormEmailTemplate
        {
            public static readonly ID ID = new ID("{4EBDCC60-4604-49D5-B41A-6D341FA88348}");

            public static class Fields
            {
                public static readonly ID Subject = new ID("{EFC5284A-964C-4263-A524-BA6432660058}");
                public static readonly ID From = new ID("{C6C97A9B-EFBA-452A-B555-428D37835DD6}");
                public static readonly ID BodyRichText = new ID("{A52B2D20-6B6E-4963-A4A7-FC90A0DDE503}");
                public static readonly ID BodyText = new ID("{C5FC824D-2854-4681-9DD7-495354278F6D}");
                public static readonly ID BCC = new ID("{45069CF4-B4A3-48D2-8593-0C5F3B953C93}");
                public static readonly ID SendingMailToUser = new ID("{D264F760-37F3-4EFD-881A-5F7AD022CECE}");
                public static readonly ID PrivacyPolicyLink = new ID("{970E21A5-34B8-431E-8F89-16C8DE204F9B}");
                public static readonly ID TermsAndConditionsLink = new ID("{E5B3742D-91AB-4408-8C86-3998DE9FC9EF}");
                public static readonly ID RequestedArrangeTitle = new ID("{20023626-8365-4C96-AAE7-1088DA28B67D}");
                public static readonly ID RequestedArrangeTimeTitle = new ID("{C13EFDC7-06DF-4A44-BE34-A91634BC5A30}");
                public static readonly ID RequestedCallBackTitle = new ID("{C20FAB8E-3D5A-4808-B08F-073698E15803}");
                public static readonly ID GivenMobileTitle = new ID("{B132F148-5DA4-46A8-B3EB-7A018FE2ABC6}");
                public static readonly ID RequestedBrochureTitle = new ID("{969F33A0-2D43-4FF6-8ACE-A4028B50FF3F}");
                public static readonly ID BrochureAddressTitle = new ID("{E2C8EB7A-D90C-4C25-BDEA-6FFBB747CD37}");
                public static readonly ID EnquiryNoteTitle = new ID("{53537BBC-7E13-4180-A204-3A52F102ED27}");
                public static readonly ID ReferredMailTitle = new ID("{E7030342-494E-4B66-AE31-E646AA71C78C}");
                public static readonly ID TimeOfDayTitle = new ID("{8A659C38-0616-41BD-BA76-C183FB926230}");
                public static readonly ID SearchAndAlertsImage = new ID("{99D3DE80-5753-4A7F-94F1-1FDDB62B39D4}");
                public static readonly ID SavedPropertiesImage = new ID("{D8C688B8-C258-4A88-A34C-B663D7F5EAFF}");
                public static readonly ID MortgageCalculatorImage = new ID("{2329044D-E024-4E12-B334-85B7F0AC601E}");
                public static readonly ID AccessMyHomeImage = new ID("{96550A26-07F1-4ED5-97B5-9C40E61DE1A0}");
                public static readonly ID MyHomeSignInImage = new ID("{4A02C122-F478-40B5-AC12-B869985C37E8}");
                public static readonly ID OurVisionImage = new ID("{B236F142-CC8C-453D-A870-FBC627BA1907}");
                public static readonly ID AccessMyHomeLink = new ID("{BA83DAC0-A4C3-46CB-BC26-8A80835B924D}");
                public static readonly ID MyHomeCreateAccountLink = new ID("{1ADD61DD-C3A0-4678-AEB6-D9ADA93950E6}");
                public static readonly ID SignInLink = new ID("{44E6DE00-3F93-45F9-AB6F-04459132E7AF}");
                public static readonly ID UnsubscribeLink = new ID("{8EF2B3FE-632E-4229-BA8A-E137C8ECE989}");
                public static readonly ID OurVisionLink = new ID("{CC4A1FA3-8B87-4C8F-A04B-D24CFA130A30}");
            }
        }

        public static class UserEmailTemplate
        {
            public static readonly ID ID = new ID("{4EBDCC60-4604-49D5-B41A-6D341FA88348}");

            public static class Fields
            {
                public static readonly ID BCC = new ID("{D17EE5EE-D675-43F6-984A-1DE87E2B67B9}");
                public static readonly ID PrivacyPolicyLink = new ID("{672FF03C-8CE5-4DAB-914C-4EEAFE0BB835}");
                public static readonly ID TermsAndConditionsLink = new ID("{713A94D8-5F93-42E9-B504-BF839D601CC6}");
                public static readonly ID RequestedArrangeTitle = new ID("{51BF4252-E3E0-40FF-8BC4-B63E290FBE08}");
                public static readonly ID RequestedArrangeTimeTitle = new ID("{F31CFA57-3BD6-4DD1-916F-E0870867D764}");
                public static readonly ID RequestedCallBackTitle = new ID("{75C8E711-6322-4572-8865-F0F19D0F94C5}");
                public static readonly ID GivenMobileTitle = new ID("{2C3C22A8-C7E6-418C-AD18-4E69DD978DB1}");
                public static readonly ID TimeOfDayTitle = new ID("{3EB64017-5E63-4772-8C37-0FC97F218875}");
                public static readonly ID RequestedBrochureTitle = new ID("{358C2125-CE24-453B-9E44-8153FF0FD6EA}");
                public static readonly ID BrochureAddressTitle = new ID("{5A33927D-9308-4CC6-A2AF-E1F56AEB938F}");
                public static readonly ID EnquiryNoteTitle = new ID("{E390A048-CE94-4970-B0C6-9FBA7F97E05D}");
                public static readonly ID ReferredMailTitle = new ID("{2BE05807-81EC-4CFA-8D50-4B82667EA18A}");
                public static readonly ID AccessMyHomeImage = new ID("{6FCAF1E3-0343-4684-9F54-424C0C82FE79}");
                public static readonly ID SearchAndAlertsImage = new ID("{2A91EDAA-A2C1-4FD7-A05D-CA9CBFD5298A}");
                public static readonly ID SavedPropertiesImage = new ID("{FB76995F-7F60-48D3-882F-7F791360DD3B}");
                public static readonly ID MortgageCalculatorImage = new ID("{82F8CC76-2A40-4124-B1AD-CFC8CA712B9E}");
                public static readonly ID MyHomeSignInImage = new ID("{81503057-4574-4BA3-B016-0C213FA02737}");
                public static readonly ID AccessMyHomeLink = new ID("{DB7DAF57-4501-4B64-A1D1-D625FDBF3460}");
                public static readonly ID OurVisionLink = new ID("{71CFEAEA-2BC4-44A5-BC5D-E61D821A6785}");
                public static readonly ID OurVisionImage = new ID("{4640308F-6DC5-4B85-9C93-34B749981562}");
                public static readonly ID MyHomeCreateAccountLink = new ID("{65B4743F-B948-46A3-A317-8A877E712587}");
                public static readonly ID SignInLink = new ID("{6192217B-27F0-4F33-B021-37AB2FBA56BC}");
                public static readonly ID UnsubscribeLink = new ID("{EC61EC22-5B53-4326-8E7B-AAD96E33B1C0}");
                public static readonly ID Subject = new ID("{EFC5284A-964C-4263-A524-BA6432660058}");
                public static readonly ID From = new ID("{C6C97A9B-EFBA-452A-B555-428D37835DD6}");
                public static readonly ID BodyRichText = new ID("{A52B2D20-6B6E-4963-A4A7-FC90A0DDE503}");
                public static readonly ID BodyText = new ID("{C5FC824D-2854-4681-9DD7-495354278F6D}");
                public static readonly ID SendingMailToUser = new ID("{A390B550-72AD-4743-9A7D-7D6F932295C3}");
                public static readonly ID DevId = new ID("{2EDCA0F3-D086-4552-9FDC-2ACDDA53494F}");
                public static readonly ID FooterLogoLink = new ID("{5FD91FFE-0CA3-4F11-84ED-CAA7AEF470C5}");
                public static readonly ID FooterLogoImage = new ID("{8E30842B-5BE6-4288-BBDA-0EBDA0E71383}");
                public static readonly ID SummaryCommentDefault = new ID("{3308490C-803C-4320-A779-9431CA49E82C}");
                public static readonly ID SummaryCommentDefaultText = new ID("{8A205592-6EA1-419D-B6EB-C86D293ECDEC}");
            }
        }

        public static class PortfolioRequestUserFormEmailTemplate
        {
            public static readonly ID ID = new ID("{03B6AA57-45F5-4D10-801A-8C18F0A727E0}");

            public static class Fields
            {
                public static readonly ID Subject = new ID("{EFC5284A-964C-4263-A524-BA6432660058}");
                public static readonly ID From = new ID("{C6C97A9B-EFBA-452A-B555-428D37835DD6}");
                public static readonly ID BodyRichText = new ID("{A52B2D20-6B6E-4963-A4A7-FC90A0DDE503}");
                public static readonly ID BodyText = new ID("{C5FC824D-2854-4681-9DD7-495354278F6D}");
                public static readonly ID BCC = new ID("{9D32F7D5-387B-4590-B244-3DD87982FD1D}");
                public static readonly ID SendingMailToUser = new ID("{29247EF2-C5CB-4F17-A664-4336CD1C7580}");
                public static readonly ID PortfolioMagazinePDFLink = new ID("{103D37B2-2AA5-4A14-AEE4-20410609DB71}");
                public static readonly ID SignInLink = new ID("{2E754CB6-89F2-485B-B186-4776A6AC0C79}");
                public static readonly ID AccessMyHomeImage = new ID("{7A4F0D95-FD31-4425-B439-A550A7C08B10}");
                public static readonly ID PrivacyPolicyLink = new ID("{A6D5CDF4-1B95-43E6-B8D2-DAC32D630283}");
                public static readonly ID TermsAndConditionsLink = new ID("{F51081B2-4A7B-4D30-BE09-71825D2F79A0}");
                public static readonly ID UnsubscribeLink = new ID("{5DEDAFB7-E7AB-4BE7-933A-54590BA9D234}");
                public static readonly ID OurVisionLink = new ID("{31EF657D-4DD9-4C90-BBF6-DD04DC7D696A}");
                public static readonly ID OurVisionImage = new ID("{B20A2345-669A-4D78-AC5C-CC671870C144}");
                public static readonly ID GroupWebsiteUrl = new ID("{6C7FFF15-7D69-4462-8182-A4C68607FCB2}");
                public static readonly ID MyHomeSignInImage = new ID("{CBE6283E-164C-4C09-B654-5491A933E9A7}");
                public static readonly ID MyHomeCreateAccountLink = new ID("{C3FC6014-EBFE-4072-9DD4-6E54E6614020}");
                public static readonly ID SearchAndAlertsImage = new ID("{AB52BAA1-073F-438B-B736-8C61DCF79833}");
                public static readonly ID SavedPropertiesImage = new ID("{307F6206-5AD6-44B0-8882-A0D9199E11B7}");
                public static readonly ID MortgageCalculatorImage = new ID("{56365541-DF4D-4B63-B10F-4F760C5B3D1D}");
                public static readonly ID MemoTitle = new ID("{51ABF24C-2B1C-49F8-9778-0240B1AECD39}");
                public static readonly ID MemoAddress = new ID("{E7F13030-51DF-4BBA-8B80-0D7E5705E7FD}");
                public static readonly ID ThankYouHtmlElectronic = new ID("{683B2125-0245-4AC1-8D51-12CF4E275EC5}");
                public static readonly ID ThankYouHtmlPhysical = new ID("{A809AA26-49DC-4CF9-9B4C-2B6A4B02AD6D}");
                public static readonly ID DeliveryMethodHtmlPhysical = new ID("{EB479987-0685-49B4-A2AD-237579EEA6EF}");
                public static readonly ID DeliveryAddressHtml = new ID("{CB7B7D45-37A5-4543-8259-4A2697A9BA2F}");
                public static readonly ID ElectronicDownloadHtml = new ID("{DA3B8D5A-1D8C-4412-B459-E63DA607C1D9}");
                public static readonly ID TableRowHtml = new ID("{079372AF-2637-4D21-B48F-1820EA51C3A0}");
            }
        }

        public static class DynamicsDuplicationsSystemTaskEmailTemplate
        {
            public static readonly ID ID = new ID("{24697EFE-DCF7-4CB6-8C8D-838B15EE7109}");
        }

        public static class Instagram
        {
            public static readonly ID ID = new ID("{FB85C76D-07FD-41F9-8506-938B0217B148}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class Twitter
        {
            public static readonly ID ID = new ID("{8511473E-24F9-40DF-A7A8-C1CBC6823751}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class Pinster
        {
            public static readonly ID ID = new ID("{35DB6950-F74B-406A-89DA-2C3E0244DB62}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class Linkedin
        {
            public static readonly ID ID = new ID("{0082F6FD-178C-41F4-8C79-BAE7F39004F4}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class Youtube
        {
            public static readonly ID ID = new ID("{FB85C76D-07FD-41F9-8506-938B0217B148}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class Facebook
        {
            public static readonly ID ID = new ID("{BFF541D4-41DF-4EFB-B053-6A2D407AEBB4}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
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

        public static class Disclaimer
        {
            public static readonly ID ID = new ID("{9441A0B5-58AC-484F-9781-B9C385F26080}");

            public static class Fields
            {
                public static readonly ID Visible = new ID("{745A364A-89D8-4952-948B-A7AF0D803EAE}");
                public static readonly ID DisclaimerHeader = new ID("{DE1DE0B4-8D92-4330-A238-EE5F67171A9B}");
                public static readonly ID BespokeHTML = new ID("{72B78216-DF72-4AFB-B2FD-BD37A97AE7EF}");
                public static readonly ID GenericHTML = new ID("{1639C8AB-E174-4607-B546-AB22FC8761DE}");
            }
        }

        public static class ListOfDevelopments
        {
            public static readonly ID ID = new ID("{862C8220-046A-474E-AFE9-C12DBAF004A8}");

            public static class Fields
            {
                public static readonly ID Data = new ID("{35E25658-6E31-447F-BAF5-1F9C0CA06BC5}");
                public static readonly ID HideCityHeader = new ID("{F7D174B6-575F-4CE9-A517-1682FF987609}");
                public static readonly ID CityHeaderCustomText = new ID("{135FF990-A464-4B6E-A294-0A725F547C62}");
                public static readonly ID HideCountyHeader = new ID("{43E0D8DD-9CC6-4933-928B-D1053D7FFCAF}");
                public static readonly ID CountyHeaderCustomText = new ID("{6CBBF17E-99E6-4643-8119-2D6B1851D661}");
            }
        }

        public static class PropertyVirtualTourContentCard
        {
            public static readonly ID ID = new ID("{D52D7D2B-F93D-4240-89DF-3ACACC0424C5}");

            public static class Fields
            {
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class MarketingSiteSettings
        {
            public static class SettingItemEmailTracking
            {
                public static readonly ID Id = new ID("{00FFF372-038F-4A2A-BA25-6C4DBE3E0DFD}");

                public static class Fields
                {
                    public static readonly ID Value = new ID("{3DF5B128-DD7B-4503-90D1-89D33A430309}");
                    public static readonly ID SelectedRelatedItems = new ID("{99B10559-5D9B-4432-BD33-9A7438ACF5E5}");
                }
            }

            public static class EmailTrackingFolder
            {
                public static readonly ID Id = new ID("{355B6015-4F19-40FC-A63A-08565E3CCABC}");

                public static class EmailTrackingValues
                {
                    public static readonly ID PortfolioRequestConfirmationEmail = new ID("{28E5830B-6E3A-43D2-BFF5-8E2CC83BEADE}");
                    public static readonly ID RegisterInterestConfirmationEmail = new ID("{4199E124-4EA0-4710-83CE-03BB4D220452}");
                    public static readonly ID SavedSearchResultsEmail = new ID("{EF30E20C-9480-4E50-A181-CD562A47BAAE}");
                    public static readonly ID StGeorgeLandingPageConfirmationEmail = new ID("{ADAE6003-A57B-493F-A2CE-46ED3AACF9B6}");
                    public static readonly ID OwnNewIFAConfirmationEmail = new ID("{B1365D8A-39BF-48B4-97D1-D2CF1DF632D1}");
                }
            }
        }

        public static class HomeviewsBanner
        {
            public static readonly ID BrandLogo = new ID("{697E3444-7052-4BD4-8D9D-D0FC1D2AE6D3}");
            public static readonly ID StarsLogo = new ID("{5C001956-B108-4637-82E1-93514CFBA2C9}");
            public static readonly ID RedirectUrl = new ID("{AC31A49A-5613-4F2B-BFE2-2729FA363567}");
        }

        public static class OwnNewForm
        {
            public static readonly ID ID = new ID("{110E06EC-15BA-4DBE-9063-AF98F6D47404}");

            public static class Fields
            {
                public static readonly ID Header = new ID("{4B5301D3-70F2-4CBE-90FC-DE40DD29D1A4}");
                public static readonly ID Image = new ID("{512364A1-C8A9-4BC5-AE14-D496FF569FA7}");
                public static readonly ID Description = new ID("{56D48BC0-3935-4971-95B5-707227070870}");
                public static readonly ID ButtonText = new ID("{C83C130D-AF36-483A-BFFC-6143F003D91E}");
                public static readonly ID Footer = new ID("{DDD1093C-DF0E-41EE-8381-CE64A1714141}");
                public static readonly ID PrivacyPolicyLink = new ID("{6D4B1782-8230-47E2-9313-609E98F0000F}");
            }
        }

        public static class IfaContact
        {
            public static readonly ID ID = new ID("{11E98A87-0612-4D9B-ADDA-2B426E3480AD}");

            public static class Fields
            {
                public static readonly ID Label = new ID("{FAD4E2AE-134C-4E0F-87C1-3736CB38E1AA}");
                public static readonly ID Email = new ID("{481CD113-B613-42EC-8234-30BB7E9B6F3A}");
            }
        }

        public static class OwnNew
        {
            public static class EmailTemplate
            {
                public static class UserEmail
                {
                    public static readonly ID StarRatingImg = new ID("{50543B23-1EE5-457C-A66D-1647DB214C5B}");
                    public static readonly ID RatingText = new ID("{36ACA60C-8362-4EF4-8A5C-1E3F1714CC1E}");
                    public static readonly ID SignInLink = new ID("{8AA810C5-567A-4FCF-BBB8-7F5C15BD4DFF}");
                }
            }
        }

        public static class CustomBoundaries
        {
            public static readonly ID ID = new ID("{991BCFA9-559F-4649-BB38-668D2C3610F7}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            }
        }

        public static class PropertyCoordinates
        {
            public static readonly ID ID = new ID("{24321282-268F-40D4-ADA4-5F3FA54AA267}");

            public static class Fields
            {
                public static readonly ID Latitude = new ID("{9DEB8604-5F14-4EE2-9143-1C45E4F5415F}");
                public static readonly ID Longitude = new ID("{94E9FA16-842F-46BB-A0DF-89F9F26E8A2B}");
            }
        }
    }
}