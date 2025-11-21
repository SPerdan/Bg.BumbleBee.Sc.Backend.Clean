using BG.Feature.MyHome.Models;

namespace BG.Feature.MyHome.Repositories
{
    public interface IMyHomeRepository
    {
        DashboardMenuModel GetDashboardMenu(DashboardMenuModel model);
    }
}
