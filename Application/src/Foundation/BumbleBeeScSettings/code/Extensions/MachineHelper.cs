namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class MachineHelper
    {
        public static bool MachineIsContentManagement()
        {
            var machineRole = System.Configuration.ConfigurationManager.AppSettings[Constants.MachineRoles.RoleAttribute];
            return machineRole.Contains(Constants.MachineRoles.ContentManagement);
        }
    }
}