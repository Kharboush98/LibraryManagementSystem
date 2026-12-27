using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Repositories.Interfaces;

public interface IPlanRepository
{
    Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Plan> CreateAsync(Plan plan, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, Plan plan, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
