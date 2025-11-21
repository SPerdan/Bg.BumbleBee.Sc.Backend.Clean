using System.ComponentModel;

namespace BG.Foundation.ContentImport.Enums
{
    public enum ImportStatus
    {
        [Description("CREATED")]
        Created,
        [Description("UPDATED")]
        Updated,
        [Description("NOT VALID")]
        NotValid,
        [Description("UNABLE TO IMPORT")]
        UnableToImport
    }

    public enum Status
    {
        Success,
        Error
    }
}