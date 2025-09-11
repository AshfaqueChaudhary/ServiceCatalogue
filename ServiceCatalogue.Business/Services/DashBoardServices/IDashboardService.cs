using ServiceCatalogue.Business.Dtos.DashBoardDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Services.DashBoardServices
{
   public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardDataAsync();
        Task<List<DashboardViewModel>> SearchDashboardAsync(DashboardSearchCriteriaDto criteria);
    }
}
