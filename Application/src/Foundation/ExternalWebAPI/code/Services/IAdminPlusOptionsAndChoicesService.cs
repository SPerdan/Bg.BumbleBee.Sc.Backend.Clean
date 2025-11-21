using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IAdminPlusOptionsAndChoicesService
    {
        AdminPlusOptionsAndChoices GetOptionsAndChoices(string userEmail, OptionsAndChoicesParameters parameters);
        AdminPlusCategory GetOption(string userEmail, OptionsAndChoicesParameters parameters, string schemeId);
        AdminPlusStatus SetOptionsAndChoicesStyle(AdminPlusSetStyle style, PreviewAdminPlusSetStyle previewStyle, bool isPreviewMode, bool isConfirmedInPreviewMode); 
        AdminPlusStatus SetOptionsAndChoicesScheme(AdminPlusSetScheme scheme, PreviewAdminPlusSetScheme previewScheme, bool isPreviewMode, bool isConfirmedInPreviewMode);
    }
}
