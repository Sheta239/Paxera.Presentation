using Paxera.Application.DTOs;

namespace Paxera.Application.Interfaces;

public interface IUsageService
{
    Task<UsageReportResponse> ReportUsageAsync(UsageReportRequest request);
    Task<PlanStatusResponse?> GetPlanStatusAsync(Guid customerId);
    Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
}
