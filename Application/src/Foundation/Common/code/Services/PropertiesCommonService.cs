using Sitecore.Data.Items;
using System.Collections.Generic;
using BG.Foundation.Common.Repositories;
using System;
using Sitecore.Diagnostics;

namespace BG.Foundation.Common.Services
{
    public class PropertiesCommonService : IPropertiesCommonService
    {

        private readonly IPropertiesCommonRepository _propertiesCommonRepository;

        public PropertiesCommonService(IPropertiesCommonRepository propertiesCommonRepository)
        {
            _propertiesCommonRepository = propertiesCommonRepository;
        }

        public List<Item> GetPropertyHeader(Item page, bool log = false)
        {
            try
            {
                return _propertiesCommonRepository.GetPropertyHeader(page, log);
            }
            catch (Exception ex)
            {
                Log.Error($"Error calling PropertiesCommonRepository : Message: {ex.Message} StackTrace: {ex.StackTrace}", ex, this);
            }
            return new List<Item>();
        }

        public List<Item> GetPersonalizedCarouselImageSlides(Item page)
        {
            try
            {
                return _propertiesCommonRepository.GetPersonalizedCarouselImageSlides(page);
            }
            catch (Exception ex)
            {
                Log.Error($"Error calling PropertiesCommonRepository : Message: {ex.Message} StackTrace: {ex.StackTrace}", ex, this);
            }
            return new List<Item>();
        }

        public Item GetPersonalizedVideo(Item page)
        {
            try
            {
                return _propertiesCommonRepository.GetPersonalizedVideo(page);
            }
            catch (Exception ex)
            {
                Log.Error($"Error calling PropertiesCommonRepository : Message: {ex.Message} StackTrace: {ex.StackTrace}", ex, this);
            }
            return null;
        }

        public List<Item> GetPortalFeedPropertyHeader(Item page)
        {
            try
            {
                return _propertiesCommonRepository.GetPortalFeedPropertyHeader(page);
            }
            catch (Exception ex)
            {
                Log.Error($"Error calling PropertiesCommonRepository : Message: {ex.Message} StackTrace: {ex.StackTrace}", ex, this);
            }
            return new List<Item>();
        }
    }
}