using BG.Foundation.MailNotifications.Models;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IConnectToDynamicsServices
    {
        bool SendDataToDynamics(string data, EmailMessage mailModel, EmailUserMessage mailUserModel = null);
        bool SendDataToDynamics(string data);
    }
}
