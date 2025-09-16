using Paxera.Core.Entities;

namespace Paxera.Core.Interfaces;

public interface IPlanRepository
{
    Task<Plan?> GetByIdAsync(Guid id);
    Task<Plan?> GetByCustomerIdAsync(Guid customerId);
    Task<IEnumerable<Plan>> GetAllAsync();
    Task<Plan> AddAsync(Plan plan);
    Task UpdateAsync(Plan plan);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}
