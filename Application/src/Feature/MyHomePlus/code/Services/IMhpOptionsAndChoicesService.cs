using BG.Feature.MyHomePlus.Models.OptionsAndChoices;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;

namespace BG.Feature.MyHomePlus.Services
{
    public interface IMhpOptionsAndChoicesService
    {
        OptionsAndChoicesInfo GetOptionsAndChoicesInfo(OptionsAndChoicesParameters parameters);

        OptionsAndChoices GetOptionsAndChoices(OptionsAndChoicesParameters parameters);
        Scheme GetSchemeWithOptionsData(OptionsAndChoicesParameters parameters, string schemeId);
        AdminPlusStatus SetAdminPlusOptionsAndChoicesScheme(SetOptionAndChoices options, OptionsAndChoicesParameters parameters, int isConfirmed);

        AdminPlusStatus SetAdminPlusOptionsAndChoicesStyle(SetOptionAndChoices options, OptionsAndChoicesParameters parameters, int isConfirmed);
    }
}
