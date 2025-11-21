using Sitecore.Data.Items;

namespace BG.Foundation.Common.Services
{
    public interface IMhpDevelopmentService 
    {
        Item GetDevelopment(Item propertyItem);
        Item GetProperty(string siteCode, string plotCode = "");
    }
}
