using LibraryManagementSystem.Entities;
using LibraryManagementSystem.DTOs.Plan;
namespace LibraryManagementSystem.Services.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
    Task<PlanDto?> GetPlanByIdAsync(int id, CancellationToken ct = default);
    Task<Plan> CreatePlanAsync(PlanDto plan, CancellationToken ct = default);
    Task<bool> UpdatePlanAsync(int id, PlanDto planDto, CancellationToken ct = default);
    Task<bool> DeletePlanAsync(int id, CancellationToken ct = default);
}
