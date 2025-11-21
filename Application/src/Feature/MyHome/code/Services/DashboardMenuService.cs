using BG.Feature.MyHome.Models;
using BG.Feature.MyHome.Repositories;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.SessionManager.Services;
using System.Linq;

namespace BG.Feature.MyHome.Services
{
    public class DashboardMenuService : IDashboardMenuService
    {
        private readonly IMyHomeRepository _myHomeRepository;
        private readonly ISessionManagerService _sessionManagerService;

        public DashboardMenuService(IMyHomeRepository myHomeRepository, ISessionManagerService sessionManagerService)
        {
            _myHomeRepository = myHomeRepository;
            _sessionManagerService = sessionManagerService;
        }

        public DashboardMenuModel GetDashboardMenuModel()
        {
            var sessionUserProfile = _sessionManagerService.GetSessionValue<ContactInformation>(
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            var model = new DashboardMenuModel
            {
                IsMyHomePlus = sessionUserProfile?.UserProperties != null && sessionUserProfile.UserProperties.Any()
            };

            model = _myHomeRepository.GetDashboardMenu(model);

            return model;
        }
    }
}