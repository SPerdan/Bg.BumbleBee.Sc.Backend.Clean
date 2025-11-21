using System;
using System.Linq;
using System.Security;

namespace BG.Foundation.ExternalWebAPI.Models
{
    public class ConfigModel
    {
        private readonly string _connectionString;
        private string _authority;
        private string _url = null;
        private string _clientId = null;
        private string _redirectUrl = null;

        /// <summary>
        /// Constructor that parses a connection string
        /// </summary>
        /// <param name="connectionStringParam">The connection string to instantiate the configuration</param>
        public ConfigModel(string connectionStringParam)
        {
            _connectionString = connectionStringParam;
            _authority = Constants.DynamicsOData.Urls.AuthorityUrl;
            string authorityValue = GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.Authority);
            if (!string.IsNullOrEmpty(authorityValue))
            {
                Authority = authorityValue;
            }

            Url = GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.Url);
            ClientId = GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.ClientId);
            RedirectUrl = GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.RedirectUrl);

            string userPrincipalNameValue = GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.UserPrincipalName);
            if (!string.IsNullOrEmpty(userPrincipalNameValue))
            {
                UserPrincipalName = userPrincipalNameValue;
            }

            if (Guid.TryParse(GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.CallerObjectId), out Guid callerObjectId))
            {
                CallerObjectId = callerObjectId;
            }

            string versionValue = GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.Version);
            if (!string.IsNullOrEmpty(versionValue))
            {
                Version = versionValue;
            }

            if (byte.TryParse(GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.MaxRetries), out byte maxRetries))
            {
                MaxRetries = maxRetries;
            }

            if (ushort.TryParse(GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.TimeoutInSeconds), out ushort timeoutInSeconds))
            {
                TimeoutInSeconds = timeoutInSeconds;
            }

            var pwd = GetParameterValue(Constants.DynamicsOData.ConnectionStrings.Parameters.Password);
            if (!string.IsNullOrEmpty(pwd))
            {
                var ss = new SecureString();

                pwd.ToCharArray().ToList().ForEach(ss.AppendChar);
                ss.MakeReadOnly();

                Password = ss;
            }
        }

        /// <summary>
        /// The authority to use to authorize user. 
        /// Default is 'https://login.microsoftonline.com/common'
        /// </summary>
        /// <exception cref="Exception"></exception>
        public string Authority
        {
            get => _authority;
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _authority = value;
                }
                else
                {
                    throw new ArgumentNullException(nameof(value), "Service.Authority cannot be null");
                }
            }
        }
        /// <summary>
        /// The Url to the CDS environment, i.e "https://yourorg.api.crm.dynamics.com"
        /// </summary>
        public string Url
        {
            get => _url; set

            {
                if (!string.IsNullOrEmpty(value))
                {
                    _url = value;
                }
                else
                {
                    throw new ArgumentNullException(nameof(value), "Service.Url value cannot be null.");
                }
            }
        }
        /// <summary>
        /// The id of the application registered with Azure AD
        /// </summary>
        public string ClientId
        {
            get => _clientId; set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _clientId = value;
                }
                else
                {
                    throw new ArgumentNullException(nameof(value), "Service.ClientId value cannot be null.");
                }
            }
        }

        /// <summary>
        /// The Redirect Url of the application registered with Azure AD
        /// </summary>
        public string RedirectUrl
        {
            get => _redirectUrl; set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _redirectUrl = value;
                }
                else
                {
                    throw new ArgumentNullException(nameof(value), "Service.RedirectUrl value cannot be null.");
                }
            }
        }

        /// <summary>
        /// The user principal name of the user. i.e. you@yourorg.onmicrosoft.com
        /// </summary>
        public string UserPrincipalName { get; set; } = null;

        /// <summary>
        /// The password for the user principal
        /// </summary>
        public SecureString Password { get; set; } = null;

        /// <summary>
        /// The Azure AD ObjectId for the user to impersonate other users.
        /// </summary>
        public Guid CallerObjectId { get; set; }
        /// <summary>
        /// The version of the Web API to use
        /// Default is '9.1'
        /// </summary>
        public string Version { get; set; } = "9.1";
        /// <summary>
        /// The maximum number of attempts to retry a request blocked by service protection limits.
        /// Default is 3.
        /// </summary>
        public byte MaxRetries { get; set; } = 3;
        /// <summary>
        /// The amount of time to try completing a request before it will be cancelled.
        /// Default is 120 (2 minutes)
        /// </summary>
        public ushort TimeoutInSeconds { get; set; } = 120;

        /// <summary>
        /// Extracts a parameter value from a connection string
        /// </summary>
        /// <param name="parameter">The name of the parameter value</param>
        /// <returns></returns>
        private string GetParameterValue(string parameter)
        {
            try
            {
                string value = _connectionString?.Split(Constants.DynamicsOData.ConnectionStrings.ConnectionStringSeparators.SemicolonMark).FirstOrDefault(param => param.StartsWith(parameter))
                    ?.Split(Constants.DynamicsOData.ConnectionStrings.ConnectionStringSeparators.EqualMark)[1];
                if (value != null && value.ToLower() == "null")
                {
                    return string.Empty;
                }
                return value;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}