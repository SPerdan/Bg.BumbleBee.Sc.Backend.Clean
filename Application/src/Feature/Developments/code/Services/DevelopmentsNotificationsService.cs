using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Models.MailNotification;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Utils;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.MailNotifications.Helpers;
using BG.Foundation.MailNotifications.Models;
using BG.Foundation.Maps.Utils;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace BG.Feature.Developments.Services
{
    public class DevelopmentsNotificationsService : IDevelopmentsNotificationsService
    {
        private readonly ISavedSearchesService _savedSearchService;
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDevelopmentsSearchService _developmentsSearchService;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IODataServices<ContactInformation> _odataService;
        private IBingGeodataManager _bingGeodataManager { get; set; }

        public DevelopmentsNotificationsService(ISavedSearchesService savedSearchService,
            IPropertiesSearchService propertiesSearchService,
            IDevelopmentsSearchService developmentsSearchService,
            IDevelopmentsRepository developmentsRepository,
            IBingGeodataManager bingGeodataManager,
            IODataServices<ContactInformation> odataService)
        {
            _savedSearchService = savedSearchService;
            _developmentsRepository = developmentsRepository;
            _developmentsSearchService = developmentsSearchService;
            _propertiesSearchService = propertiesSearchService;
            _bingGeodataManager = bingGeodataManager;
            _odataService = odataService;
        }

        public IEnumerable<MailNotificationModel> GetMailNotificationModels()
        {
            // Custom Boundaries
            var customBoundaryList = GetCustomBoundaries();

            var savedSearches = _savedSearchService.GetSavedSearchesWithAlerts();
            var contactsInfo = GetEmailAddresses(savedSearches.Select(x => x.ContactId).Distinct());

            var minLastSendEmailDate = savedSearches.Select(x => x.DateSentEmail).Min().Value;
            var specifiedLastSendEmailDate = DateTime.SpecifyKind(minLastSendEmailDate, DateTimeKind.Utc);

            var latestProperties = _propertiesSearchService.SearchProperties(
                                                        new PropertiesQuery
                                                        {
                                                            ReleaseToInternetDate = specifiedLastSendEmailDate,
                                                            IsReleaseToInternet = true,
                                                            HasShowPrice = true
                                                        }
                                                    ).ToList();

            var lastDevelopments = _developmentsSearchService.SearchDevelopments(
                new DevelopmentsQuery
                {
                    UpdateDate = specifiedLastSendEmailDate
                }).ToList();

            var notifications = new List<MailNotificationModel>();
            var searchRecords = new List<SearchRecord>();

            foreach (var search in savedSearches)
            {
                var specifiedDateSentEmail = DateTime.SpecifyKind(search.DateSentEmail ?? search.DateCreated, DateTimeKind.Utc);
                var newProperties = latestProperties.Where(x => x.ReleaseToInternetDate > specifiedDateSentEmail);
                var newDevelopments = lastDevelopments.Where(x => x.UpdateDate > specifiedDateSentEmail);

                //setup location
                _bingGeodataManager.Latitude = SiteHtmlHelper.ConvertDoubleFromDecimal(search.Latitude);
                _bingGeodataManager.Longitude = SiteHtmlHelper.ConvertDoubleFromDecimal(search.Longitude);
                _bingGeodataManager.BoundaryEntityType = search.BoundaryEntityType;
                var boundariesSet = false;

                if (customBoundaryList.Count > 0 && IsSearchControlledLocation(customBoundaryList, search, out string boundaryName))
                {
                    boundariesSet = _bingGeodataManager.SetBoundaries(boundaryName);
                }
                else
                {
                    boundariesSet = _bingGeodataManager.SetBoundaries();
                }

                if (!boundariesSet)
                {
                    continue;
                }

                //filter properties
                var filteredProperties = newProperties.Where(t => t.IsPropertyMatch(search));
                var dynamicsDevPath = Settings.GetSetting(Constants.DynamicsData.DevelopmentsFolder);

                //group properties by developmentid
                var notificationData = filteredProperties.GroupBy(t => t.DevelopmentId).Select(t =>
                    new DevelopmentMailNotification
                    {
                        DevelopmentPage = Helper.GetRelatedPageForItem(
                            _developmentsRepository.GetItemByField(dynamicsDevPath, Constants.DynamicsData.DevelopmentIdFieldName, t.Key),
                            Templates.Pages.DevelopmentPage.ID),
                        Properties = t.ToList()
                    }).Where(notification => notification.DevelopmentPage != null).ToList();

                //add new developments
                foreach (var development in newDevelopments)
                {
                    if (notificationData.All(t => t.DevelopmentPage.ID != development.DevelopmentId))
                    {
                        notificationData.Add(new DevelopmentMailNotification
                        {
                            DevelopmentPage = _developmentsRepository.GetItem(development.DevelopmentId)
                        });
                    }
                }

                notificationData.RemoveAll(t => !IsDevelopmentInside(t, searchRecords, search));

                notifications.Add(new MailNotificationModel
                {
                    SearchId = search.Id,
                    SearchBedrooms = search.Bedrooms != null ? search.Bedrooms.ToString() : string.Empty,
                    SearchLocation = search.SearchText,
                    SearchPropertyType = search.PropertyType,
                    SearchPrice = search.Price,
                    Items = notificationData,
                    SearchBoundaryEntityType = search.BoundaryEntityType ?? string.Empty,
                    SearchLatitude = search.Latitude.ToString(CultureInfo.InvariantCulture),
                    SearchLongitude = search.Longitude.ToString(CultureInfo.InvariantCulture),
                    Email = contactsInfo.FirstOrDefault(x => x.ContactId == search.ContactId)?.EmailAddress
                });
            }

            return notifications;
        }

        private IList<ContactInfo> GetEmailAddresses(IEnumerable<Guid> contacts)
        {
            var contactsInfo = new List<ContactInfo>();
            var email = string.Empty;

            foreach (var contactId in contacts)
            {
                ContactInformation dynamicsProfile = null;
                try
                {
                    dynamicsProfile = _odataService.Load(contactId.ToString());
                }
                catch (Exception ex)
                {
                    Log.Error($"Error on calling external api, Message: {ex.Message} StackTrace: {ex.StackTrace}", ex, this);
                }

                if (dynamicsProfile != null && !string.IsNullOrWhiteSpace(dynamicsProfile.Email))
                {
                    email = dynamicsProfile.Email;
                }

                contactsInfo.Add(new ContactInfo { ContactId = contactId, EmailAddress = email });
            }

            return contactsInfo;
        }

        private bool IsDevelopmentInside(DevelopmentMailNotification developmentMailNotification, List<SearchRecord> searchRecords, SavedSearches savedSearch)
        {
            var latitude = SiteHtmlHelper.ConvertDoubleFromDecimal(savedSearch.Latitude);
            var longitude = SiteHtmlHelper.ConvertDoubleFromDecimal(savedSearch.Longitude);

            var searchRecord = searchRecords.SingleOrDefault(t => t.Latitude == latitude
                && t.Longitude == longitude
                && t.EntityType == savedSearch.BoundaryEntityType);

            if (searchRecord != null)
            {
                var dev = searchRecord.Developments.SingleOrDefault(t =>
                    t.Key.ID == developmentMailNotification.DevelopmentPage.ID);

                if (dev.Key != null)
                {
                    return dev.Value;
                }
            }
            else
            {
                searchRecord = new SearchRecord
                {
                    Longitude = longitude,
                    Latitude = latitude,
                    EntityType = savedSearch.BoundaryEntityType,
                    Developments = new Dictionary<Item, bool>()
                };
                searchRecords.Add(searchRecord);
            }

            var isInside = _bingGeodataManager.IsInBoundary(
                                    double.Parse(developmentMailNotification.DevelopmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.Latitude]?.Value),
                                    double.Parse(developmentMailNotification.DevelopmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.Longitude]?.Value));
            searchRecord.Developments.Add(developmentMailNotification.DevelopmentPage, isInside);
            return isInside;
        }

        public EmailMessage GetNotificationEmailMessageData(Database db)
        {
            var emailTemplate = db.GetItem(Settings.GetSetting(Constants.EmailNotification.EmailNotificationTemplate));

            return new EmailMessage()
            {
                Subject = emailTemplate.Fields[Foundation.BaseTemplates.Templates.BaseEmailTemplate.Fields.Subject].Value,
                From = emailTemplate.Fields[Foundation.BaseTemplates.Templates.BaseEmailTemplate.Fields.From].Value,
                BodyRichText = emailTemplate.Fields[Foundation.BaseTemplates.Templates.BaseEmailTemplate.Fields.BodyRichText].Value,
                BodyText = emailTemplate.Fields[Foundation.BaseTemplates.Templates.BaseEmailTemplate.Fields.BodyText].Value
            };
        }

        public string GetPropertyUrl(PropertyItem propertyItem, Item developmentItem)
        {
            return _developmentsRepository.GetPropertyUrl(propertyItem, developmentItem);
        }

        public Image GetImageData(Item item, ID fieldId)
        {
            return MediaItemHelper.GetImageData(item, fieldId);
        }

        public string GetDevelopmentUrl(ID developmentId)
        {
            return _developmentsRepository.GetDevelopmentUrl(developmentId);
        }

        public string GetFullResultsUrl(string url, string searchLocation, string searchBedrooms, string searchPropertyType, string searchPrice, string latitude, string longitude, string boundaryEntityType)
        {
            var queryStrings = new List<KeyValuePair<WebsiteQueryStrings, string>>
            {
                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchLocation, searchLocation),

                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchNoOfBedrooms, searchBedrooms),

                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchPropertyType, searchPropertyType),

                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchPrice, HttpUtility.UrlEncode(searchPrice)),

                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchLongitude, HttpUtility.UrlEncode(longitude)),

                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchLatitude, HttpUtility.UrlEncode(latitude)),

                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchBoundaryEntityType, boundaryEntityType)
            };

            return QueryStringsHelper.AppendQueryStrings(url, queryStrings, false);
        }

        public void UpdateDateSendNotification(Guid savedSearchId, DateTime date)
        {
            var savedSearch = _savedSearchService.GetSavedEntryItem(savedSearchId);

            if (savedSearch == null) return;

            savedSearch.DateSentEmail = date;
            _savedSearchService.Update(savedSearch);
        }

        public bool SendNotificationEmail(EmailMessage emailTemplate, bool isHtml, bool addHeader = false, bool log = false)
        {
            return SendMailHelper.SendEmail(
                                    emailTemplate.Subject,
                                    emailTemplate.From,
                                    emailTemplate.To,
                                    emailTemplate.BodyRichText,
                                    emailTemplate.BodyText,
                                    true,
                                    addHeader: addHeader, 
                                    log: log
                                );
        }

        public bool IsSearchControlledLocation(List<CustomBoundary> customBoundaryList, SavedSearches search, out string boundaryName)
        {
            foreach (var customBoundary in customBoundaryList)
            {
                if (
                    search.SearchText.IndexOf(customBoundary.BoundaryName.Replace("-", " "), StringComparison.OrdinalIgnoreCase) != -1
                    &&
                    search.BoundaryEntityType.IndexOf(customBoundary.BoundaryEntityType, StringComparison.OrdinalIgnoreCase) != -1
                )
                {
                    boundaryName = customBoundary.BoundaryName;
                    return true;
                }
            }

            boundaryName = string.Empty;
            return false;
        }

        public List<CustomBoundary> GetCustomBoundaries()
        {
            var customBoundaryList = new List<CustomBoundary>();
            var customBoundariesFolder = ItemExtensions.GetItemById(Templates.CustomBoundaries.ID);

            if (customBoundariesFolder != null)
            {
                var customBoundaryItems = customBoundariesFolder.GetChildren().ToList();

                foreach (var customBoundary in customBoundaryItems.Select(customBoundary => customBoundary.Fields[Templates.CustomBoundaries.Fields.Text]))
                {
                    if (!string.IsNullOrWhiteSpace(customBoundary.ToString()) && customBoundary.Value.Split('|').Length == 2)
                    {
                        customBoundaryList.Add(
                            new CustomBoundary()
                            {
                                BoundaryName = customBoundary.Value.Split('|')[0].Trim(),
                                BoundaryEntityType = customBoundary.Value.Split('|')[1].Trim()
                            }
                        );
                    }
                }
            }

            return customBoundaryList;
        }

        private sealed class SearchRecord
        {
            public double Longitude { get; set; }
            public double Latitude { get; set; }
            public string EntityType { get; set; }
            public Dictionary<Item, bool> Developments { get; set; }

            public SearchRecord()
            {
                Developments = new Dictionary<Item, bool>();
            }
        }
    }
}