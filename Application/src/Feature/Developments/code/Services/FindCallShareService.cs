using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using Sitecore.Diagnostics;
using System;

namespace BG.Feature.Developments.Services
{
    public class FindCallShareService : IFindCallShareService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        public FindCallShareService(IDevelopmentsRepository developmentsRepository)
        {
            _developmentsRepository = developmentsRepository;
        }

        public FindCallShare PopulateFindCallShare(string developmentId)
        {
            try
            {
                var findCallShare = _developmentsRepository.GetFindCallShare(developmentId);
                findCallShare.DataSourceItem = _developmentsRepository.GetRenderingDataSourceItem();

                return findCallShare;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }
    }
}