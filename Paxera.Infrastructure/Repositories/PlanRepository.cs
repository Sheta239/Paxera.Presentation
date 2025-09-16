using Microsoft.EntityFrameworkCore;
using Paxera.Core.Entities;
using Paxera.Core.Interfaces;
using Paxera.Infrastructure.Data;

namespace Paxera.Infrastructure.Repositories;

public class PlanRepository : IPlanRepository
{
    private readonly ApplicationDbContext _context;

    public PlanRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Plan?> GetByIdAsync(Guid id)
    {
        return await _context.Plans.FindAsync(id);
    }

    public async Task<Plan?> GetByCustomerIdAsync(Guid customerId)
    {
        return await _context.Plans
            .FirstOrDefaultAsync(p => p.CustomerId == customerId);
    }

    public async Task<IEnumerable<Plan>> GetAllAsync()
    {
        return await _context.Plans.ToListAsync();
    }

    public async Task<Plan> AddAsync(Plan plan)
    {
        plan.CreatedAt = DateTime.UtcNow;
        plan.UpdatedAt = DateTime.UtcNow;
        
        _context.Plans.Add(plan);
        return plan;
    }

    public async Task UpdateAsync(Plan plan)
    {
        plan.UpdatedAt = DateTime.UtcNow;
        _context.Plans.Update(plan);
    }

    public async Task DeleteAsync(Guid id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan != null)
        {
            _context.Plans.Remove(plan);
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Plans.AnyAsync(p => p.Id == id);
    }
}
