using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using Sitecore;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public class PhasesService : IPhasesService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDevelopmentsService _developmentsService;

        public PhasesService(IDevelopmentsRepository developmentsRepository,
            IDevelopmentsService developmentsService)
        {
            _developmentsRepository = developmentsRepository;
            _developmentsService = developmentsService;
        }
        public IEnumerable<Phase> PhasesList()
        {
            var resultsList = new List<Phase>();

            try
            {
                bool developmentCompleted = _developmentsService.IsDevelopmentCompleted();
                var phasesItems = _developmentsRepository.GetSiblingPhases(Context.Item);

                if (phasesItems == null)
                {
                    return new List<Phase>();
                }

                foreach (var phaseItem in phasesItems)
                {
                    var phaseModel = _developmentsRepository.GetPhase(phaseItem);
                    if (phaseModel == null)
                    {
                        continue;
                    }

                    var relatedDynamicsItem = _developmentsService.GetRelatedDynamicsItem(phaseItem);

                    if (!developmentCompleted)
                    {
                        phaseModel.PriceRange = _developmentsService.GetDevelopmentPriceRange(string.Empty, relatedDynamicsItem, out int count);
                    }
                    resultsList.Add(phaseModel);
                }

                return resultsList;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<Phase>();
        }
    }
}