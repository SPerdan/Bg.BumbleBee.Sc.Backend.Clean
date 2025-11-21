using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public class AdminPlusPropertyService : IAdminPlusPropertyService
    {
        private readonly IMhpApiHandlerService _mhpApiHandlerService;
        private static readonly string PropertyApiPath = Settings.GetSetting(Constants.AdminPlusSettings.MhpPropertyApi);
        private static readonly string UserPropertiesApi = Settings.GetSetting(Constants.AdminPlusSettings.MhpUserPropertiesApi);

        public AdminPlusPropertyService(IMhpApiHandlerService mhpApiHandlerService)
        {
            _mhpApiHandlerService = mhpApiHandlerService;
        }

        public AdminPlusProperty GetAdminPlusProperty(string userEmail, string siteCode, string plotCode, string categoryType = "", string marketingNumber = "")
        {
            var property = new AdminPlusProperty();
            try
            {
                var requestParams = new Dictionary<string, string>
                {
                    { Constants.AdminPlusRequestHeaders.UserEmail, userEmail },
                    { Constants.AdminPlusRequestHeaders.SiteCode, siteCode },
                    { Constants.AdminPlusRequestHeaders.PlotCode, plotCode },
                    { Constants.AdminPlusRequestHeaders.MarketingNumber, marketingNumber }
                };

                property = _mhpApiHandlerService.Get<AdminPlusProperty>(PropertyApiPath, requestParams);

                if (property?.FillingCabinet != null && !string.IsNullOrWhiteSpace(categoryType))
                {
                    property.FillingCabinet = property.FillingCabinet.Where(q => q.Id.ToLower().Equals(categoryType.ToLower())).ToList();
                    foreach (var filing in property.FillingCabinet)
                    {
                        foreach (var document in filing.Documents)
                        {
                            document.Date = Convert.ToDateTime(document.Date).ToString("dd MMMM yyyy h:mm tt");
                            document.FileSize = SiteHtmlHelper.ConvertBytesToReadableSize(document.FileSize);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error property GetAdminPlusProperty {ex.Message}", this);
            }

            return property;
        }

        public List<AdminPlusProperty> GetAdminPlusUserProperties(string userEmail)
        {
            var adminPlusProps = new List<AdminPlusProperty>();
            try
            {
                var requestParams = new Dictionary<string, string>
                {
                    { Constants.AdminPlusRequestHeaders.UserEmail, userEmail }
                };

                adminPlusProps = _mhpApiHandlerService.Get<List<AdminPlusProperty>>(UserPropertiesApi, requestParams);
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error in GetAdminPlusUserProperties {ex.Message}", this);
            }

            return adminPlusProps;
        }
    }
}