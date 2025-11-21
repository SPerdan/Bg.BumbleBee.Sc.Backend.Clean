using BG.Feature.Awards.Models;
using BG.Feature.Awards.Repositories;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;

namespace BG.Feature.Awards.Services
{
    public class AwardsService : IAwardsService
    {
        private readonly IAwardsRepository _awardsRepository;

        public AwardsService(IAwardsRepository awardsRepository)
        {
            _awardsRepository = awardsRepository;
        }

        public IEnumerable<AwardYear> GetAwardsYears()
        {
            try
            {
                return _awardsRepository.GetAwardsYears();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<AwardYear>();
        }
    }
}