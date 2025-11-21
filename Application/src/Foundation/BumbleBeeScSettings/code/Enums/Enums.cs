namespace BG.Foundation.BumbleBeeScSettings.Enums
{
    public enum MediaType
    {
        /// <summary>
        /// Media will be stored in Images folder in media Library.
        /// </summary>
        Images,

        /// <summary>
        /// Media will be stored in Files folder in media Library.
        /// </summary>
        Files,

        /// <summary>
        /// Media will be stored in Videos folder in media Library.
        /// </summary>
        Videos
    }

    public enum FieldTypes
    {
        RichText,
        SimpleText,
        Image,
        MultiList,
        Date,
        Reference
    }
}