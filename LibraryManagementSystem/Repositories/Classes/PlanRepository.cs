using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagementSystem.Repositories.Classes;

public class PlanRepository : IPlanRepository
{
    private readonly LibraryDbContext _dbContext;

    public PlanRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
    {
        var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        return plans;
    }

    public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var plan = await _dbContext.Plans.FindAsync([id], ct);
        return plan;
    }

    public async Task<Plan> CreateAsync(Plan plan, CancellationToken ct = default)
    {
        _dbContext.Plans.Add(plan);
        await _dbContext.SaveChangesAsync(ct);
        return plan;
    }

    public async Task<bool> UpdateAsync(int id, Plan plan, CancellationToken ct = default)
    {
        var selectedPlan = await GetByIdAsync(id, ct);
        if (selectedPlan is null) return false;

        selectedPlan.DurationDays = plan.DurationDays;
        selectedPlan.Name = plan.Name;
        selectedPlan.Price = plan.Price;
        selectedPlan.Description = plan.Description;
        selectedPlan.IsActive = plan.IsActive;

        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var plan = await GetByIdAsync(id, ct);
        if (plan is null) return false;

        _dbContext.Plans.Remove(plan);
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }
}
