namespace BG.Foundation.InteractiveBrochuresImport.Models
{
    public class ImportStatus
    {
        public bool brochureUploadSuccessful { get; set; }
        public bool cloudUploadSuccessful { get; set; }
        public bool sitecoreItemCreationSuccessful { get; set; }
        public string feedbackMessaging { get; set; }

        public ImportStatus()
        {
            brochureUploadSuccessful = false;
            cloudUploadSuccessful = true;
            sitecoreItemCreationSuccessful = false;
            feedbackMessaging = "";
        }
    }
}