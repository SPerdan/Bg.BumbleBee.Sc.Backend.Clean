using BG.Feature.Developments.Models.MailNotification;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.MailNotifications.Models;
using Sitecore.Data;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IDevelopmentsNotificationsService
    {
        IEnumerable<MailNotificationModel> GetMailNotificationModels();

        EmailMessage GetNotificationEmailMessageData(Database db);

        string GetPropertyUrl(PropertyItem propertyItem, Item developmentItem);

        Image GetImageData(Item item, ID fieldId);

        string GetDevelopmentUrl(ID developmentId);

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "<Pending>")]
        string GetFullResultsUrl(string url, string searchLocation, string searchBedrooms, string searchPropertyType, string searchPrice, string latitude, string longitude, string boundaryEntityType);

        void UpdateDateSendNotification(Guid savedSearchId, DateTime date);

        bool SendNotificationEmail(EmailMessage emailTemplate, bool isHtml, bool addHeader = false, bool log = false);

        bool IsSearchControlledLocation(List<CustomBoundary> customBoundaryList, SavedSearches search, out string boundaryName);

        List<CustomBoundary> GetCustomBoundaries();
    }
}