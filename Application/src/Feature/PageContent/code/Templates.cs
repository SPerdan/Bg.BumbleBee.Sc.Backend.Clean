using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class Statistics
        {
            public static readonly ID ID = new ID("{47B76528-41E3-45D6-A78F-C6A28452E65C}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{74E5866F-8F75-4837-8091-3026A4476403}");
                public static readonly ID StatisticsTileSource = new ID("{F53C8311-ADDC-455F-8D4B-D35D4C6F4697}");
            }
        }

        public static class StatisticsTile
        {
            public static readonly ID ID = new ID("{E03FF724-E17B-41B4-9B64-249328D6DD23}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID DescriptionText = new ID("{D61C420D-C437-4473-8ED6-B3ED5B2C852F}");
            }
        }

        public static class TwoColumnsCard
        {
            public static readonly ID ID = new ID("{D8B998B1-E4B1-4933-A1FF-15A020CE68C2}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Thumbnail = new ID("{69E0F6C4-DC6C-442E-A0EA-2C2CDCB37CA0}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID Media = new ID("{75CFF88B-9456-4CB8-8739-3119807130D1}");
                public static readonly ID VideoSubtitle = new ID("{24D635F3-5415-454C-BD2A-EB639DCCB9C6}");
                public static readonly ID TextContent = Foundation.BaseTemplates.Templates.Base.RichText;
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
            }
        }

        public static class TwoColumnsCardParametersSettings
        {
            public static readonly ID ID = new ID("{A0980711-63D3-49A7-AC07-E1F3165C378F}");

            public static class Fields
            {
                public static readonly ID ComponentArrangement = new ID("{67D6B60A-7FC7-42B0-9121-CD44E5F462BD}");
                public static readonly string ComponentArrangement_FieldName = "Position";
                public static readonly ID Theme = new ID("{2E04219E-7B14-432C-BC41-701032A0E413}");
                public static readonly string Theme_FieldName = "Theme";
            }
        }

        public static class CarouselCardsContainer
        {
            public static readonly ID ID = new ID("{02C42AC5-C3EE-4F5F-A8AD-77DF47F96979}");

            public static class Fields
            {
                public static readonly ID CarouselCards = new ID("{A3597EF9-C043-4C50-ADE1-2434A638E9E5}");
            }
        }

        public static class CarouselCard
        {
            public static readonly ID ID = new ID("{8B65F55D-5EA9-48B4-8EAA-CA6CB5E325D6}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{42750966-30BF-4E0A-A34D-8655349D5451}");
                public static readonly ID Title = new ID("{1F80CFE8-B9BF-4515-88E6-4A631FCAB066}");
                public static readonly ID Address = new ID("{1ABF89E9-1F36-410F-9E5F-54BBDDE8EFD5}");
                public static readonly ID PriceRange = new ID("{6D23E36D-630E-4B30-BB71-AD8F1A1A2336}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class ImageCarousel
        {
            public static readonly ID ID = new ID("{64CDF156-2DCA-49BA-9017-7B58A07B0361}");

            public static class Fields
            {
                public static readonly ID ImageItems = new ID("{84D862A9-4237-4992-97FB-23AC21788009}");
                public static readonly ID FindOutMoreIconImage = new ID("{7E8866DF-96DD-486B-BAE3-5779CE04FE24}");
            }
        }

        public static class ImageCarouselSlide
        {
            public static readonly ID ID = new ID("{89398406-A647-4675-A6B6-23CA93D3379A}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID ShowCaption = new ID("{84B8C2EE-1A6A-4929-BE1B-7C2C7E77157B}");
                public static readonly ID CaptionText = new ID("{AACCAEFE-D584-406B-A690-CD766D9F5D01}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class BoardOfDirectors
        {
            public static class Fields
            {
                public static readonly ID BoardOfDirectorsSelectItems = new ID("{11561824-782B-4493-96FA-8ADFEC139F3D}");
            }
        }

        public static class Director
        {
            public static class Fields
            {
                public static readonly ID Image = new ID("{BA651CB7-230C-44DC-9AE5-E1928A827DDE}");
                public static readonly ID TextContent = Foundation.BaseTemplates.Templates.Base.RichText;
                public static readonly ID Name = new ID("{83C64FBA-5913-4C46-A5A7-8AE847E34E58}");
                public static readonly ID Title = new ID("{32D4CDA1-26E8-4D95-A070-327EB407E450}");
            }
        }

        public static class Page
        {
            public static readonly ID ID = new ID("{76FA0D8E-5E4B-4E77-B2FB-E134D6D09751}");

            public static class Fields
            {
                public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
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

        public static class Paragraph
        {
            public static readonly ID ID = new ID("{9D6E9372-40DA-46FE-AC00-8BF783C0D093}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                public static readonly ID Title = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID AppendDevelopmentPhaseName = new ID("{80C33AD7-C4EA-4117-B8EA-7EB6B19D640D}");
            }
        }

        public static class LinkButtonContainer
        {
            public static readonly ID ID = new ID("{A919F3DC-8780-4860-90F2-E75E259733F6}");

            public static class Fields
            {
                public static readonly ID SelectLinkItems = new ID("{A348575B-6206-4555-B519-0EBA5B3BD89C}");
            }
        }

        public static class ButtonsSettingsParameterRendering
        {
            public static readonly ID ID = new ID("{5FD43A19-8110-441C-8F0F-D24F105B3044}");

            public static class Fields
            {
                public static readonly ID ButtonsLevel = new ID("{AAFBECBF-3110-4B84-97CB-EE446CAC5C81}");
                public static readonly string ButtonsLevel_FieldName = "Buttons Level";
            }
        }

        public static class SharePrice
        {
            public static class Fields
            {
                public static readonly ID Link = new ID("{0F084584-EE2F-486F-9F72-797AB0FBEE60}");
            }
        }

        public static class SimpleContentCard
        {
            public static readonly ID ID = new ID("{7D9C2712-0BEF-4AAE-B79B-3E8B98E7FB6E}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{90AB17E9-0FF5-4E27-8BB7-4D9BAD01315C}");
                public static readonly ID Title = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Text = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class SimpleContentCardList
        {
            public static readonly ID ID = new ID("{FA9409FD-B06F-406F-91A8-EFB1C8E37992}");

            public static class Fields
            {
                public static readonly ID SimpleContentCards = new ID("{5926CEA5-8BEB-4A72-B495-9F9E2844B5AB}");
            }
        }

        public static class GetDirections
        {
            public static readonly ID ID = new ID("{4A1B13AE-AC53-441F-B4E5-D2C726252F7C}");

            public static class Fields
            {
                public static readonly ID Latitude = new ID("{2A26E8E8-4893-4B44-87DB-8B6FFDE70F2F}");
                public static readonly ID Longitude = new ID("{D452FE3C-2405-4C0F-810D-96A2DBF36AF7}");
                public static readonly ID Location = new ID("{81671B05-6F9C-4C49-81B5-E0D64F261EFB}");
                public static readonly ID MapUrl = new ID("{E7B09BDF-2308-40BC-B737-371ABBFD7042}");
            }
        }

        public static class DownloadContentCard
        {
            public static readonly ID ID = new ID("{61E4B390-FD84-4BF9-8377-4135B69DEB16}");

            public static class Fields
            {
                public static readonly ID DownloadIcon = new ID("{6E7A1B03-5390-425C-8DAC-041B6AC66068}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID Image = new ID("{74E5866F-8F75-4837-8091-3026A4476403}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID MediaLinkIcon = new ID("{DE400FC4-951F-41D3-9F47-C2BDD57B069D}");
                public static readonly ID MediaLink = new ID("{75CFF88B-9456-4CB8-8739-3119807130D1}");
            }
        }

        public static class Tabbed
        {
            public static readonly ID ID = new ID("{609A4721-255A-490E-8BA9-5E821DB3CCD4}");

            public static class Fields
            {
                public static readonly ID TitleTabbed = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            }
        }

        public static class TabbedContent
        {
            public static readonly ID ID = new ID("{90690296-82EC-4D65-9695-48971D87F5A8}");

            public static class Fields
            {
                public static readonly ID ListTabbed = new ID("{11561824-782B-4493-96FA-8ADFEC139F3D}");
            }
        }

        public static class Announcement
        {
            public static readonly ID ID = new ID("{465D7CD1-9A9C-43F2-BD5B-2A23AB8443F9}");

            public static class Fields
            {
                public static readonly ID BackgroundImage = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID Text = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                public static readonly ID Title = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            }
        }

        public static class ShareSocialIcons
        {
            public static readonly ID ID = new ID("{54800EAB-BE7C-4DCC-84AE-AF5BC2329D62}");

            public static class Fields
            {
                public static readonly ID Icons = new ID("{956414B4-9E12-4023-AE00-E346FD595FE0}");
            }
        }

        public static class SimpleIconItem
        {
            public static readonly ID ID = new ID("{D8E11F94-A14F-44E1-9FD8-EABCD6F29279}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Icon = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
            }
        }

        public static class RichtTextContent
        {
            public static readonly ID ID = new ID("{8B34821A-6125-4C80-9CF3-D755B2F438C0}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
            }
        }

        public static class Accordion
        {
            public static readonly ID ID = new ID("{ADC6FF21-45CC-4ED0-A60F-B81801611A06}");

            public static class Fields
            {
                public static readonly ID IsTabActive = new ID("{0F2EE6D4-3667-4695-9104-0F8784E10F38}");
                public static readonly ID TabTitle = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Tabs = new ID("{11561824-782B-4493-96FA-8ADFEC139F3D}");
            }
        }

        public static class SpecificationCard
        {
            public static readonly ID ID = new ID("{7B42E23A-1F84-43F7-BD9E-2043FABE4991}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID IconZoom = new ID("{FAE4AE70-245A-4A44-8A90-3701959DA9E1}");
                public static readonly ID ImageDescription = new ID("{5CF99DF0-44C1-4C76-960D-ED59B0551CF8}");
                public static readonly ID Title = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Text = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
            }
        }

        public static class Gallery
        {
            public static readonly ID ID = new ID("{1E003E86-D930-4B34-A8D3-F3661322B675}");

            public static class Fields
            {
                public static readonly ID Categories = new ID("{8664F9E6-CDAD-4EAD-88B8-B2E21F08D20E}");
            }
        }

        public static class GalleryCategory
        {
            public static readonly ID ID = new ID("{25BA63CD-3D8E-44B5-8E2C-C4B1B7FE5247}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Sliders = new ID("{C444DFD8-D72D-4B81-AB94-BFC5C29F531D}");
            }
        }

        public static class GallerySlider
        {
            public static readonly ID ID = new ID("{6B152652-A92D-402E-BACF-A7F978C33F69}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Items = new ID("{166950C2-F49E-4030-A2C8-9A0E338C6C46}");
            }
        }

        public static class GallerySliderParametersSettings
        {
            public static readonly ID ID = new ID("{7C613F60-E6D6-4B42-8D66-84D9E2AF44E6}");

            public static class Fields
            {
                public static readonly ID ItemsToBeDisplayed = new ID("{993BEE32-E3C0-49E9-ACC8-DD157D40AF65}");
                public static readonly string ItemsToBeDisplayed_FieldName = "Items To Be Displayed";
                public static readonly ID Theme = new ID("{2E04219E-7B14-432C-BC41-701032A0E413}");
                public static readonly string Theme_FieldName = "Theme";
            }
        }

        public static class OneImageRow
        {
            public static readonly ID ID = new ID("{7C56D144-1A6C-462A-9433-0113014C1D8F}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID ThumbnailWidth = new ID("{D5321EEA-2EB2-431D-9D1B-427074BDBA8E}");
            }
        }

        public static class TwoImagesRows
        {
            public static readonly ID ID = new ID("{FBA20C41-DFE9-438E-AF2B-9FE815F3C14C}");

            public static class Fields
            {
                public static readonly ID TopImageText = new ID("{A01CA128-2D10-4E3E-8008-1BB12CE6A509}");
                public static readonly ID TopImage = new ID("{B7B79E56-9C8E-4CF1-B35F-A47BA7503410}");
                public static readonly ID TopImageThumbnailWidth = new ID("{734EAF1B-C651-4B81-8202-F1090629985D}");
                public static readonly ID BottomImageText = new ID("{C20B6085-AF9A-49C1-942D-6E9BC991FA3E}");
                public static readonly ID BottomImage = new ID("{37F868F9-2BD8-473D-95F9-8B52C3323A62}");
                public static readonly ID BottomImageThumbnailWidth = new ID("{13846E1F-8B2E-49BF-BADD-846773C7B76F}");
            }
        }

        public static class OneVideoRow
        {
            public static readonly ID ID = new ID("{657CE15C-F428-4CAE-AC53-875457A8490C}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Media = new ID("{75CFF88B-9456-4CB8-8739-3119807130D1}");
                public static readonly ID Thumbnail = new ID("{69E0F6C4-DC6C-442E-A0EA-2C2CDCB37CA0}");
                public static readonly ID ThumbnailWidth = new ID("{778852FD-E188-4259-AF95-FD7EB291E938}");
            }
        }

        public static class TwoVideosRows
        {
            public static readonly ID ID = new ID("{05A76B3F-CFD7-41B5-A393-C64919043598}");

            public static class Fields
            {
                public static readonly ID TopText = new ID("{F8006DEC-8F36-48A6-A5CC-6B69174234CD}");
                public static readonly ID TopMedia = new ID("{7B859A59-B2FD-4812-9274-3A95FDBA854B}");
                public static readonly ID TopVideoThumbnail = new ID("{5CDE5B6D-521B-4017-A3AF-FBEFD748684D}");
                public static readonly ID TopImageThumbnailWidth = new ID("{C08751E7-0192-4172-9A98-4A00C1064DF7}");
                public static readonly ID BottomText = new ID("{40473260-436A-442B-9E26-FCEF6B3B9E4C}");
                public static readonly ID BottomMedia = new ID("{6256AACD-B136-408F-8240-4974DDDBC388}");
                public static readonly ID BottomVideoThumbnail = new ID("{7FD63627-E008-4D1D-A220-8F3AF13E5607}");
                public static readonly ID BottomImageThumbnailWidth = new ID("{D4D5B4DF-CAAE-4149-B807-8F4B971591FD}");
            }
        }

        public static class OneIframeRow
        {
            public static readonly ID ID = new ID("{998FFAE8-5D85-405A-A449-3AAC8881AE84}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Media = new ID("{75CFF88B-9456-4CB8-8739-3119807130D1}");
                public static readonly ID Thumbnail = new ID("{69E0F6C4-DC6C-442E-A0EA-2C2CDCB37CA0}");
                public static readonly ID ThumbnailWidth = new ID("{778852FD-E188-4259-AF95-FD7EB291E938}");
            }
        }

        public static class TwoIframesRows
        {
            public static readonly ID ID = new ID("{33520444-574B-4A72-BEEB-5067E90FD111}");

            public static class Fields
            {
                public static readonly ID TopText = new ID("{F8006DEC-8F36-48A6-A5CC-6B69174234CD}");
                public static readonly ID TopMedia = new ID("{7B859A59-B2FD-4812-9274-3A95FDBA854B}");
                public static readonly ID TopMediaThumbnail = new ID("{5CDE5B6D-521B-4017-A3AF-FBEFD748684D}");
                public static readonly ID TopImageThumbnailWidth = new ID("{C08751E7-0192-4172-9A98-4A00C1064DF7}");
                public static readonly ID BottomText = new ID("{40473260-436A-442B-9E26-FCEF6B3B9E4C}");
                public static readonly ID BottomMedia = new ID("{6256AACD-B136-408F-8240-4974DDDBC388}");
                public static readonly ID BottomMediaThumbnail = new ID("{7FD63627-E008-4D1D-A220-8F3AF13E5607}");
                public static readonly ID BottomImageThumbnailWidth = new ID("{D4D5B4DF-CAAE-4149-B807-8F4B971591FD}");
            }
        }

        public static class VerticalAccordion
        {
            public static readonly ID ID = new ID("{43ACDB0E-A358-44F5-A998-93F650B42A04}");

            public static class Fields
            {
                public static readonly ID Image = new ID("{74E5866F-8F75-4837-8091-3026A4476403}");
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Tabs = new ID("{11561824-782B-4493-96FA-8ADFEC139F3D}");
                public static readonly ID TabColor = new ID("{0A2BE429-BC90-44BD-A296-FB444D8EC2E3}");
                public static readonly ID TabTextColor = new ID("{5CCACA1A-D968-435D-9FC6-5544B0508638}");
                public static readonly string TabColor_FieldName = "Mobile Tab Color";
                public static readonly string TabTextColor_FieldName = "Mobile Tab Text Color";
                public static readonly string TabTitle_FieldName = "Tab Title";
            }
        }

        public static class TextButtonCard
        {
            public static readonly ID ID = new ID("{A782C2D9-CF9F-4481-9F55-4EFDE339FD89}");

            public static class Fields
            {
                public static readonly ID ApplyTransparentBackground = new ID("{DC8B8BC8-81F2-4370-AE26-2063AC52B18F}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Description = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                public static readonly ID ButtonsLevel = new ID("{AAFBECBF-3110-4B84-97CB-EE446CAC5C81}");
                public static readonly string ButtonsLevel_FieldName = "Buttons Level";
            }
        }

        public static class Showcase
        {
            public static readonly ID ID = new ID("{BF38FBD8-062F-4349-AB61-7AB25F708204}");

            public static class Fields
            {
                public static readonly ID SourceItem = new ID("{2576207E-6068-46A6-ABE4-BB5E653B7E8F}");
                public static readonly ID ReferencedType = new ID("{D6F3DE56-BBD1-4244-B92C-EDD895385835}");
                public static readonly ID ContentType = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                public static readonly ID Date = new ID("{6E8724D3-38F1-428F-99ED-8658FF001FF2}");
                public static readonly ID Image = new ID("{74E5866F-8F75-4837-8091-3026A4476403}");
            }
        }

        public static class VirtualTourContentCard
        {
            public static readonly ID ID = new ID("{D52D7D2B-F93D-4240-89DF-3ACACC0424C5}");

            public static class Fields
            {
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class TimelineCardsContainer
        {
            public static readonly ID ID = new ID("{77045838-C791-48A1-A0DC-93A6C950398C}");

            public static class Fields
            {
                public static readonly ID TimelineCards = new ID("{4EDCCC34-7740-44E0-910B-256E3F51C48F}");
            }
        }

        public static class TimelineCard
        {
            public static readonly ID ID = new ID("{D8168AF1-C5A9-4553-AFF4-2E5DF6BED4CE}");
        }

        public static class EventCalendar
        {
            public static readonly ID ID = new ID("{96275B6E-AC65-4C4C-BF0E-5713BE7F5C10}");

            public static class Fields
            {
                public static readonly ID StartDate = new ID("{688F9793-D18A-4542-8600-EF29246D8FB4}");
                public static readonly ID EndDate = new ID("{DC5E904F-1700-4B04-BDD1-4BB23EF8C196}");
                public static readonly ID ExcludeTime = new ID("{1EEAC3A3-BB53-47D3-9AAC-1C61FDC96074}");
            }
        }

        public static class MortgageCalculator
        {
            public static readonly ID ID = new ID("{DA283934-BA0D-4904-8E0A-C1E8225ECECF}");

            public static class Fields
            {
                public static readonly ID ShowLinks = new ID("{B230EB55-5A5E-48D9-A7D8-96848AD94C4B}");
            }
        }

        public static class GenericNews
        {
            public static class GenericNewsArticle
            {
                public static readonly ID ID = new ID("{A0CCDBCE-612B-468F-8E37-EEBAC01A43A6}");

                public static class Fields
                {
                    public static readonly ID TypeOfCategory = new ID("{C4E14F25-C0C4-4A96-B396-042A452A7AB8}");
                    public static readonly ID ShortDescription = Foundation.BaseTemplates.Templates.Base.ShortDescription;
                    public static readonly ID Date = new ID("{6E8724D3-38F1-428F-99ED-8658FF001FF2}");
                    public static readonly ID Title = Foundation.BaseTemplates.Templates.Base.Title;
                    public static readonly ID Image = Foundation.BaseTemplates.Templates.Base.SingleImage;
                    public static readonly ID Description = Foundation.BaseTemplates.Templates.Base.DescriptionText;
                }
            }

            public static class GenericNewsPage
            {
                public static readonly ID ID = new ID("{845022E8-2A98-47F5-B707-59F79B837154}");
            }

            public static class Categories
            {
                public static class Fields
                {
                    public static readonly ID Value = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
                }
            }
        }

        public static class TravelTimelineCardsFolder
        {
            public static readonly ID ID = new ID("{9609BB8B-0E12-479F-82A3-CC7F9752A0B1}");

            public static class Fields
            {
                public static readonly ID TravelTimelineThemeColour = Foundation.BaseTemplates.Templates.BaseTheme.Fields.Primary;
            }
        }

        public static class TravelTimelineCard
        {
            public static readonly ID ID = new ID("{CD2835BC-AB3E-4DF9-B9D8-8E07CF4B4BFC}");

            public static class Fields
            {
                public static readonly ID LandmarkTitle = new ID("{4A5D11EB-0334-456F-BF30-FA6EFF0F7293}");
                public static readonly ID Distance = new ID("{DDA68ACD-C1D4-40FA-AE4E-A9A657E33F3D}");
                public static readonly ID Measure = new ID("{6A53BB4F-A7B8-45F2-BCD9-66953A11A48F}");
                public static readonly ID Text = Foundation.BaseTemplates.Templates.Base.SingleText;
                public static readonly ID ListTravelTypesMethodsTimes = new ID("{5A7C0F70-8EF7-483A-813E-5BC949687A7A}");
            }
        }

        public static class TravelTypeTimePeriod
        {
            public static readonly ID ID = new ID("{4C81B9D0-199C-4AAE-BA8E-425D76DD2D66}");

            public static class Fields
            {
                public static readonly ID IconType = new ID("{E86197D9-D614-4A56-9C31-8ECD16F8E270}");
                public static readonly ID IconImage = Foundation.BaseTemplates.Templates.Base.SingleImage;
                public static readonly ID Time = new ID("{E17DF5FC-67A0-4B69-B686-DD57C9BF59A9}");
                public static readonly ID Period = new ID("{6F81D43D-7970-4F0A-90FF-4818782ECE55}");
                public static readonly ID Text = Foundation.BaseTemplates.Templates.Base.SingleText;
            }
        }

        public static class TravelTimelineData
        {
            public static class TravelDistances
            {
                public static readonly ID ID = new ID("{D550E236-28AC-4749-9828-7B212E8656DE}");

                public static class Fields
                {
                    public static readonly ID Miles = new ID("{F1384159-9663-48E2-8F2D-D81D3DB4FECE}");
                    public static readonly ID Mile = new ID("{F25EEA7A-F38F-4F1D-BC4A-79516C2E476A}");
                }
            }
        }

        public static class GenericContainer
        {
            public static readonly ID ID = new ID("{9FC9A2B4-581A-4F97-9884-CF69A8A1E6D2}");

            public static class Fields
            {
                public static readonly ID ComponentTitle = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
            }
        }

        public static class MarketingMediaCard
        {
            public static readonly ID ID = new ID("{2502453E-6D7D-4669-AA36-27C403D5E381}");

            public static class Fields
            {
                public static readonly ID InteractIcon = new ID("{A5C7218B-577C-4243-BDBB-4BC25D39BD57}");
                public static readonly ID DownloadIcon = new ID("{DC6CCBBA-CBF1-4003-8FAA-67F1A1FA14F8}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID Image = new ID("{74E5866F-8F75-4837-8091-3026A4476403}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID MediaLink = new ID("{75CFF88B-9456-4CB8-8739-3119807130D1}");
            }
        }

        public static class HomeviewWidget
        {
            public static readonly ID ID = new ID("{0CC76C4B-81DD-4EB0-A0C6-E32253B7C847}");

            public static class Fields
            {
                public static readonly ID Script = new ID("{B7E7BA43-20B9-4DA2-8ADA-97608C2A1A40}");
            }
        }

        public static class MyHomePlusPages
        {
            public static readonly ID MyHomePlusPropertyPage = BG.Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage;
        }

        public static class Pages
        {
            public static class DevelopmentPage
            {
                public static readonly ID ID = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");

                public static class Fields
                {
                    public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                }
            }

            public static class PhasePage
            {
                public static readonly ID ID = new ID("{37469EDA-3FB1-4500-B023-1E809E900E2B}");

                public static class Fields
                {
                    public static readonly ID Title = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                }
            }
        }
    }
}