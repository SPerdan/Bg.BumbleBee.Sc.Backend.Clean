using BG.Feature.Developments.Repositories;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public class PropertyVirtualTourContentCardService : IPropertyVirtualTourContentCardService
    {
        private readonly IPropertyVirtualTourContentCardRepository _propertyVirtualTourContentCardRepository;
        private readonly IDevelopmentsRepository _developmentsRepository;

        public PropertyVirtualTourContentCardService(IPropertyVirtualTourContentCardRepository propertyVirtualTourContentCardRepository, IDevelopmentsRepository developmentsRepository)
        {
            _propertyVirtualTourContentCardRepository = propertyVirtualTourContentCardRepository;
            _developmentsRepository = developmentsRepository;
        }

        public Item GetPropertyVirtualTourContentCards(ID propertyId)
        {
            var propertyPage = _developmentsRepository.GetItem(propertyId);
            return _propertyVirtualTourContentCardRepository.GetPropertyVirtualTourContentCards(propertyPage);
        }
    }
}