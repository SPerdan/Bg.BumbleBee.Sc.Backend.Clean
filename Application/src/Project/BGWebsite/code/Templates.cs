using Sitecore.Data;

namespace BG.Project.BGWebsite
{
    public static class Templates
    {
        public static class TrackingQueryParameter
        {
            public static readonly ID ID = new ID("{802CF7FE-AE78-46A0-9905-A7D97ED90EEE}");

            public static class Fields
            {
                public static readonly ID TrackingQueryParameterValues = new ID("{E6A42EBC-0EF9-49DC-AD1F-430DBEEA9DAA}");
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
                public static readonly ID Sliders = new ID("{C444DFD8-D72D-4B81-AB94-BFC5C29F531D}");
            }
        }

        public static class GallerySlider
        {
            public static readonly ID ID = new ID("{6B152652-A92D-402E-BACF-A7F978C33F69}");

            public static class Fields
            {
                public static readonly ID Items = new ID("{166950C2-F49E-4030-A2C8-9A0E338C6C46}");
            }
        }
    }
}