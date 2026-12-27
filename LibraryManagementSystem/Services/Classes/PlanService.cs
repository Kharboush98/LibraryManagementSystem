using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Services.Interfaces;
using AutoMapper;
using LibraryManagementSystem.DTOs.Plan;

namespace LibraryManagementSystem.Services.Classes;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepo;
    private readonly IMapper _mapper;

    public PlanService(IPlanRepository planRepo, IMapper mapper)
    {
        _planRepo = planRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
    {
        var plans = await _planRepo.GetAllAsync(ct);
        return plans;
    }

    public async Task<PlanDto?> GetPlanByIdAsync(int id, CancellationToken ct = default)
    {
        var plan = await _planRepo.GetByIdAsync(id, ct);
        var mapPlan = _mapper.Map<PlanDto>(plan);
        return mapPlan;
    }

    public async Task<Plan> CreatePlanAsync(PlanDto planDto, CancellationToken ct = default)
    {
        var mapPlan = _mapper.Map<Plan>(planDto);
        var plan = await _planRepo.CreateAsync(mapPlan, ct);
        return plan;
    }

    public async Task<bool> UpdatePlanAsync(int id, PlanDto planDto, CancellationToken ct = default)
    {
        var plan = await _planRepo.GetByIdAsync(id, ct);
        if (plan is null) return false;

        var mapPlan = _mapper.Map<Plan>(planDto);
        var updated = await _planRepo.UpdateAsync(id, mapPlan, ct);
        return updated;
    }

    public async Task<bool> DeletePlanAsync(int id, CancellationToken ct = default)
    {
        var plan = await _planRepo.GetByIdAsync(id, ct);
        if (plan is null) return false;

        await _planRepo.DeleteAsync(id, ct);
        return true;
    }
}
