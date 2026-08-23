using TrainingCenterBusinessLayer.DTOs.Dashboard;

namespace TrainingCenterBusinessLayer.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDTO> GetSummaryAsync();
    }
}