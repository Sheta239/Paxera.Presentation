using AutoMapper;
using Paxera.Application.DTOs;
using Paxera.Application.Interfaces;
using Paxera.Core.Entities;
using Paxera.Core.Interfaces;

namespace Paxera.Application.Services;

public class UsageService : IUsageService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UsageService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UsageReportResponse> ReportUsageAsync(UsageReportRequest request)
    {
        var customer = await _unitOfWork.Customers.GetByIdWithPlanAsync(request.CustomerId);
        
        if (customer == null)
        {
            return new UsageReportResponse
            {
                Success = false,
                Message = "Customer not found"
            };
        }

        if (customer.Plan == null)
        {
            return new UsageReportResponse
            {
                Success = false,
                Message = "Customer has no active plan"
            };
        }

        var usageResult = customer.Plan.TryUseCount(request.UsageCount);
        
        if (usageResult.Success)
        {
            await _unitOfWork.Plans.UpdateAsync(customer.Plan);
            await _unitOfWork.SaveChangesAsync();
        }

        var response = _mapper.Map<UsageReportResponse>(usageResult);
        response.IsExpired = customer.Plan.IsExpired;
        response.InGracePeriod = customer.Plan.IsInGracePeriod;
        response.IsOverused = customer.Plan.IsOverused;
        
        return response;
    }

    public async Task<PlanStatusResponse?> GetPlanStatusAsync(Guid customerId)
    {
        var customer = await _unitOfWork.Customers.GetByIdWithPlanAsync(customerId);
        
        if (customer?.Plan == null)
            return null;

        return _mapper.Map<PlanStatusResponse>(customer.Plan);
    }

    public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
    {
        var customers = await _unitOfWork.Customers.GetAllWithPlansAsync();
        
        return _mapper.Map<IEnumerable<CustomerDto>>(customers);
    }
}
