using Sitecore.Sites;

namespace BG.Foundation.Dictionary.Repositories
{
    public interface IDictionaryRepository
    {
        Models.Dictionary Get(SiteContext site);
    }
}
