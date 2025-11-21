using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class Pages
        {
            public static class MyHomePlusDevelopmentPage
            {
                public static readonly ID ID = new ID("{9CF396BB-0C31-4346-9C93-31FD327B2603}");

				public static class Fields
				{
					public static readonly ID RelatedDevelopment = new ID("{D6CB8B6F-BE37-49A4-8512-C2515F5A8582}");
					public static readonly ID Properties = new ID("{180711E8-A6F0-486F-90F1-C32FE3940E4C}");
					public static readonly ID Completed = new ID("{37589CFF-C7BB-459C-AD03-332729BD55AA}");
					public static readonly ID PreviewImage = new ID("{3BDB6E54-EE66-4A5A-AC38-03DCAA65730F}");
					public static readonly ID Brand = new ID("{F9CE4F9C-CC54-4BDB-BC7A-289306A597EA}");
					public static readonly ID Address = new ID("{7C5E8148-B9F9-44BD-AF57-3AC1E072A809}");
                    public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
					public static readonly ID SmallImage = new ID("{6A2F2ECD-4E0D-487F-B273-E0BC9FD149F6}");
					public static readonly ID Latitude = new ID("{7757E381-9FD7-4183-877A-F1BF34216369}");
					public static readonly ID Longitude = new ID("{661A1757-573A-49BE-A1FC-1D5E68E9B3E3}");
					public static readonly ID Icon = new ID("{FDA608C8-97AF-4ED5-8855-DD026A6DBCC2}");
					public static readonly ID MeetTheTeam = new ID("{800C313F-253A-4F44-A13E-73C5030CE02D}");
					public static readonly ID ConstructionProgress = new ID("{04A02071-8B18-40CF-9244-D2BEA289C899}");
					public static readonly ID AboutMyDevelopment = new ID("{2BE97C4D-3B3A-4536-BD22-C07C9C866082}");
				}
			}

            public static class MyHomePlusMeetTheTeamPage
            {
                public static readonly ID ID = new ID("{EC78A6FC-5700-4156-981E-EA19971D0A34}");
            }
		}

        public static class DevelopmentBrand
		{
			public static readonly ID ID = new ID("{5DAE2EC4-9098-4EEA-8CB0-B72258EDEE9F}");

            public static class Fields
            {
                public static readonly ID Name = new ID("{D1B24250-40F7-49E9-BF2B-FDA2A0C386AE}");
                public static readonly ID Logo = new ID("{F21520E9-5686-47D6-A263-2B3CC348A555}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class ContactCard
        {
            public static readonly ID ID = new ID("{38986930-260C-424F-A5A3-46AA42CB2ECE}");

            public static class Fields
            {
                public static readonly ID Image = Foundation.BaseTemplates.Templates.Base.SingleImage;
                public static readonly ID SecondColumnTitle = new ID("{73BD41D1-B14B-49B3-8D7B-C6428A4EF24B}");
                public static readonly ID SecondColumn = new ID("{9D8AFFCC-609F-4355-8920-3B243DB2EF03}");
                public static readonly ID ThirdColumnTitle = new ID("{EC4E4FB5-FF10-45FB-A17F-B1CD4133BA3F}");
                public static readonly ID ThirdColumn = new ID("{E48A8717-6E82-49F1-8B8F-E3A4B3B42293}");
            }
        }

        public static class PropertyTableIcons
        {
            public static class Fields
            {
                public static readonly ID ActiveIcon = new ID("{006CF499-6127-441D-B1A1-CE44C9410B28}");
                public static readonly ID HoverIcon = new ID("{0D40B147-16BA-43D7-871F-86AD85E0795A}");
                public static readonly ID DisabledIcon = new ID("{73B6AA32-A5B8-429A-AE82-B8016D4C967D}");
            }
        }

        public static class ContactCardsContainer
        {
            public static class Fields
            {
				public static readonly ID ContactCards = new ID("{B0026CB3-646E-4A80-A88B-B119712A78BC}");
            }
        }

        public static class ConstructionProgressPage
        {
            public static readonly ID ID = Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressPage;

            public static class Fields
            {
                public static readonly ID FilterArticlesBy = new ID("{532924DF-2016-47DE-90F2-C8AA8EC9E3BD}");
            }
        }

        public static class ConstructionProgressArticle
        {
            public static class Fields
            {
                public static readonly ID ArticleDate = new ID("{2392AADC-B461-40D2-92A7-B4ADC225E687}");
                public static readonly ID ArticlePhase = new ID("{3F10FA08-1345-477A-9D60-D197E9C04C36}");
                public static readonly ID PageTitle = Foundation.BaseTemplates.Templates.Base.PageTitle;
                public static readonly ID Description = Foundation.BaseTemplates.Templates.Base.ShortDescription;
                public static readonly ID Image = Foundation.BaseTemplates.Templates.Base.SingleImage;
            }
        }

        public static class BuyingProcess
        {
            public static readonly ID  ID = new ID("{78551E40-8CFA-4232-9BA2-75DC03516B9B}");
            
            public static class Fields
            {
                public static readonly ID Tabs = new ID("{11561824-782B-4493-96FA-8ADFEC139F3D}");
            }
        }

        public static class BuyingProcessTab
        {
            public static readonly ID  ID = new ID("{27F42B8B-BA2E-423A-ADFE-937AFB52C0D3}");

            public static class Fields
            {
                public static readonly ID PurchaseStatus = new ID("{E51FF245-C41F-4417-843D-6CF862C69DFB}");
                public static readonly ID LeftContent = new ID("{60EA774D-AFC4-4D26-B2BF-CA79DAD4A29C}");
                public static readonly ID RightContent = new ID("{25AF16F0-0FBD-492A-80D9-442F3B8F77B2}");
                public static readonly ID PrimaryButtonLink = new ID("{9687EAD6-A263-457D-81CA-0A5ADC8C21CB}");
                public static readonly ID ContactButtonLabel = new ID("{B251AC62-7D0E-43E6-B589-FAA387BD77BD}");
                public static readonly ID ShowContactButton = new ID("{F7350338-83F4-46BB-9963-7423DA129D77}");
            }
        }

        public static class PurchaseStatus
        {
            public static readonly ID ID = new ID("{48F9D03D-8305-43B2-BD90-64A91A00C5AB}");

            public static class Fields
            {
                public static readonly ID Text = Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText;
                public static readonly ID Value = Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue;
            }
        }

        public static class FilingCabinet
        {
            public static readonly ID ID =new ID("{1E7D375E-0B57-4BAC-8249-225C0774B369}");

            public static class Fields
            {
                public static readonly ID SourceItems = new ID("{70D6684D-BB61-4DEE-8BEE-02E69F5F2B31}");
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
            }
        }

        public static class FilingCabinetItems
        {
            public static readonly ID ID = new ID("{94E746A4-85EA-41DB-AFD6-40E478704B98}");

            public static class Fields
            {
                public static readonly ID Label = new ID("{00CEF1EB-8658-41FD-A984-B08A91336C6C}");
                public static readonly ID CategoryType = new ID("{9DB46359-1224-4D20-A688-DF400A0179C2}");
                public static readonly ID DataId = new ID("{34CB8761-5161-44F5-8113-36B1E69DB8EB}");
            }
        }

        public static class FilingCabinetIcons
        {
            public static class Fields
            {
                public static readonly ID Icon = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
            }
        }

        public static class Guide
        {
            public static readonly ID ID = new ID("{933F3C2B-2F32-4CB1-B749-B8CD3400164F}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Image = Foundation.BaseTemplates.Templates.Base.SingleImage;
                public static readonly ID SubSectionsHeadingLabel = new ID("{9521C830-FA44-49C3-A8DC-F0213AF5A9E2}");
                public static readonly ID DownloadSectionHeadingLabel = new ID("{8561756B-9A11-4812-B14C-17B8E48E8801}");
            }
        }

        public static class GuideSection
        {
            public static readonly ID ID = new ID("{E743A4D6-CB7B-47DD-8F4B-71469DFAC142}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{1652A53C-05FB-412C-9168-3AB8D3701FB6}");
                public static readonly ID SectionImage = new ID("{5FAA25F3-00BB-40B5-AA69-3DE4427BA029}");
                public static readonly ID SectionIcon =new ID("{5997BE68-3264-4C91-9D39-DCCF7B55B78B}");
                public static readonly ID SectionId = new ID("{585634DD-7F62-4157-BB99-85F367D7FADD}");
            }
        }
        public static class PropertyOptionUpgradesBuyingLiving
        {
            public static class Fields
            {
                public static readonly ID OptionAndChoicesCardImage = new ID("{4CB83F1A-B54F-4555-8C10-0D7639F9FF50}");
                public static readonly ID OptionAndChoicesPageLink = new ID("{F48B778D-6F63-4232-BE94-4688AC009D78}");
                public static readonly ID UpgradesCardImage = new ID("{0A21D45B-5CD4-4581-B279-849AA6AEAF2F}");
                public static readonly ID UpgradesPageLink = new ID("{E2DAE676-ECEA-427E-BF78-B217E926358A}");
                public static readonly ID BuyingGuideCardImage = new ID("{628BFA81-73DB-4B73-8EF5-83259754EC49}");
                public static readonly ID BuyingGuidePageLink = new ID("{38318AF3-EB41-44E3-B521-A30A7BE6B16C}");
                public static readonly ID LivingGuideCardImage = new ID("{18ADF3BA-5328-4C15-8C5E-6C17D46B2369}");
                public static readonly ID LivingGuidePageLink = new ID("{9DC7B07D-2982-4B3A-A524-CB6D0D35B96C}");
            }
        }

        public static class OptionAndChoices
        {
            public static class Fields
            {
                public static readonly ID ChoicesSubmitted = new ID("{102FF636-6D05-403C-B82A-3C19E553C34B}");
                public static readonly ID ChoicesSubmittedNonInteractive = new ID("{C84B6BBC-4A57-4210-A467-567A05D19D56}");
                public static readonly ID Notification = new ID("{92215F37-46D9-458B-8B47-CD501F54F0CA}");
                public static readonly ID ChoicesToBeMade = new ID("{6FCDEC0B-9501-4A2C-9D81-13997CF76CFB}");
                public static readonly ID ChoicesToBeMadeNonInteractive = new ID("{590C19F6-2066-40CA-8FA4-1A670E363C83}");
                public static readonly ID RoomDescription = new ID("{ABD6A1F2-7488-450C-B1B9-17007D2B7984}");
                public static readonly ID RoomDescriptionSelected = new ID("{AED802A0-1BC4-426E-8B06-C1A79E280564}");
                public static readonly ID InfoSelected = new ID("{EF767594-22CB-4A1B-AB3A-D9B330F091C6}");
                public static readonly ID InfoSelectedWithOptionsActiveHeader = new ID("{916C47CE-4A6A-4673-89ED-368180E2FF5D}");
                public static readonly ID InfoSelectedWithOptionsActiveHeaderNonInteractive = new ID("{5CAA1C68-A206-430C-8F86-BB36F5B45273}");
                public static readonly ID InfoSelectedWithOptionsActive = new ID("{101085E9-6141-47F3-8371-6C3B528FFC03}");
                public static readonly ID InfoSelectedWithOptionsActiveNonInteractive = new ID("{F6424FEC-6007-40F9-8BC7-0606C560CE53}");
                public static readonly ID PopupMessage = new ID("{5F2FE8E4-C722-428B-B4D2-0AEFB775A7F5}");
                public static readonly ID ThankYouMessage = new ID("{9B9DBC30-2E3B-4778-A622-73CA6C625622}");
                public static readonly ID ThankYouPageImage = new ID("{F2E83254-39DA-44AC-A582-08FEB598B33E}");
            }
        }

        public static class Upgrades
        {
	        public static class Fields
	        {
		        public static readonly ID UpgradesTitle = new ID("{3D82A4F0-8C4C-4DDE-8827-674AE757675C}");
		        public static readonly ID UpgradesDescription = new ID("{73968F67-3A26-4801-BCCA-7FCBCC425489}");
		        public static readonly ID UpgradesDescriptionNonInteractive = new ID("{368E09F9-9084-4933-898A-00D4C2E137F8}");
                public static readonly ID SelectUpgradesTitle = new ID("{F66FBB87-12CD-4946-A449-1C6E2A2BD3F7}");
                public static readonly ID SelectUpgradesDescription = new ID("{EDC544F4-209A-4074-A83B-D2FFBE2872A4}");
                public static readonly ID SelectUpgradesDescriptionNonInteractive = new ID("{AAC91B08-41FD-465D-9F0A-FDAA29FFB29D}");
                public static readonly ID SelectOptionsText = new ID("{1F052BF1-FAE1-439F-8285-9002040AFC23}");
                public static readonly ID SelectOptionsTextNonInteractive = new ID("{C5B8042E-8976-41ED-8D95-C182A1A5F822}");
                public static readonly ID ConfirmSelectionDescription = new ID("{4960DEF8-1910-4B89-85ED-7F579C1BE873}");
                public static readonly ID SelectedOptionDescriptionText = new ID("{2775E447-DCDD-449C-B8FC-1379FA2A2517}");
		        public static readonly ID SelectedOptionText = new ID("{F05AF68F-4A47-483D-B37D-F7D1E29E91A3}");
                public static readonly ID SelectedOptionDescriptionTextNonInteractive = new ID("{01DBD5DD-F404-4CBA-B63E-295A5A9C3477}");
                public static readonly ID SelectedOptionTextNonInteractive = new ID("{B77DFD9A-8F84-4F61-9FA5-75EB99153954}");
                public static readonly ID ConfirmedUpgradesDescription = new ID("{74411351-382D-48AC-B51C-D4B70C183F6D}");
                public static readonly ID ConfirmedUpgradesText = new ID("{40D2E1A1-21BA-42EB-BDBC-9BFCD697CB4A}");
                public static readonly ID ConfirmedUpgradesDescriptionNonInteractive = new ID("{DF1EE52C-FC1F-4106-AC71-690622B0285F}");
                public static readonly ID ConfirmedUpgradesTextNonInteractive = new ID("{8D677AB3-5729-4272-B93F-1815BC7A1950}");
                public static readonly ID ThankYouDescription = new ID("{5201052A-673F-409A-BCFE-FD376792DB9F}");
				public static readonly ID ThankYouPageImage = new ID("{C2AFBA19-02FE-4335-BC0C-B3472443D3EE}");
				public static readonly ID ErrorMessageNoSelection = new ID("{D071CA3C-E581-4BD7-B2E1-0AA5290D0AF2}");
            }
        }

    }
}