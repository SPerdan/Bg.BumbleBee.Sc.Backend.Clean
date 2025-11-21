using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IAdminPlusPropertyService
    {
        AdminPlusProperty GetAdminPlusProperty(string userEmail, string siteCode, string plotCode, string categoryType = "", string marketingNumber = "");
        List<AdminPlusProperty> GetAdminPlusUserProperties(string userEmail);
    }
}
