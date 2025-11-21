using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.MailNotifications.Helpers;
using BG.Foundation.MailNotifications.Models;
using System.Net.Http;
using System.Text;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public class ConnectToDynamicsServices : IConnectToDynamicsServices
    {
        private ConnectToDynamicsRepository _connectToDynamicsRepository;

        //constructor used for unit tests so we can mock the httpClient
        public ConnectToDynamicsServices(HttpClient httpClient)
        {
            _connectToDynamicsRepository = new ConnectToDynamicsRepository(httpClient);
        }

        public ConnectToDynamicsServices() { }

        public bool SendDataToDynamics(string data, EmailMessage mailModel, EmailUserMessage mailUserModel = null)
        {
            if (_connectToDynamicsRepository == null)
            {
                _connectToDynamicsRepository = new ConnectToDynamicsRepository();
            }

            var result = _connectToDynamicsRepository.PostRetry(
                new StringContent(data, Encoding.UTF8, Constants.DynamicsOData.GeneralSetting.ApplicationJson));

            if(mailUserModel != null && mailUserModel.SendingMailToUser)
            {
                SendMail(mailUserModel);
            }

            if (result.Result != null && result.Result.IsSuccessStatusCode)
            {
                return true;
            }

            SendMail(mailModel);

            return false;
        }

        public bool SendDataToDynamics(string data)
        {
            if (_connectToDynamicsRepository == null)
            {
                _connectToDynamicsRepository = new ConnectToDynamicsRepository();
            }

            var result = _connectToDynamicsRepository.PostRetry(
                new StringContent(data, Encoding.UTF8, Constants.DynamicsOData.GeneralSetting.ApplicationJson));

            if (result.Result != null && result.Result.IsSuccessStatusCode)
            {
                return true;
            }

            return false;
        }

        private void SendMail(EmailMessage emailMessage)
        {
            if (!string.IsNullOrWhiteSpace(emailMessage.BCC))
            {
                SendMailHelper.SendEmail(emailMessage.Subject, emailMessage.From, emailMessage.To, emailMessage.BodyRichText,
                    emailMessage.BodyText, true, emailMessage.BCC);
            }
            else
            {
                SendMailHelper.SendEmail(emailMessage.Subject, emailMessage.From, emailMessage.To, emailMessage.BodyRichText,
                    emailMessage.BodyText, true);
            }
        }
    }
}