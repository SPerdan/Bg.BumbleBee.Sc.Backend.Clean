namespace BG.Feature.Developments.Services
{
    public interface ISendNotificationEmailService
    {
        void SendNotificationEmail(bool api = false);
    }
}