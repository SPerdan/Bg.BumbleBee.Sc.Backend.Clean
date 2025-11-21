namespace BG.Foundation.Common.Services
{
    public interface ITrackingDetailsCookieService
    {
        bool IgnoreTrackingUtm(string param);
        void UpdateApplicationScope();
        string GetUtmParams();
    }
}
