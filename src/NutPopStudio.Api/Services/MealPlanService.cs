using Microsoft.EntityFrameworkCore;
using NutPopStudio.Api.Data;
using NutPopStudio.Api.Dtos;
using NutPopStudio.Api.Models;

namespace NutPopStudio.Api.Services;

public class MealPlanService
{
    private readonly AppDbContext _context;

    public MealPlanService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MealPlanDto>> GetAllAsync()
    {
        return await _context.MealPlans
            .Include(mp => mp.Patient)
            .OrderByDescending(mp => mp.CreatedAt)
            .Select(mp => ToDto(mp))
            .ToListAsync();
    }

    public async Task<MealPlanDto?> GetByIdAsync(int id)
    {
        var mealPlan = await _context.MealPlans
            .Include(mp => mp.Patient)
            .FirstOrDefaultAsync(mp => mp.Id == id);

        if (mealPlan == null)
            return null;

        return ToDto(mealPlan);
    }

    public async Task<MealPlanDto?> CreateAsync(CreateMealPlanDto dto)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(
                p => p.Id == dto.PatientId);

        if (patient == null)
            return null;

        var activePlans = await _context.MealPlans
            .Where(mp =>
                mp.PatientId == dto.PatientId &&
                mp.IsActive)
            .ToListAsync();

        foreach (var plan in activePlans)
        {
            plan.IsActive = false;
        }

        var mealPlan = new MealPlan
        {
            PatientId = dto.PatientId,
            Title = dto.Title,
            Content = dto.Content,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.MealPlans.Add(mealPlan);

        await _context.SaveChangesAsync();

        mealPlan.Patient = patient;

        return ToDto(mealPlan);
    }

    public async Task<bool> UpdateAsync(int id, UpdateMealPlanDto dto)
    {
        var mealPlan = await _context.MealPlans
            .FirstOrDefaultAsync(mp => mp.Id == id);

        if (mealPlan == null)
            return false;

        mealPlan.Title = dto.Title;
        mealPlan.Content = dto.Content;
        mealPlan.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var mealPlan = await _context.MealPlans
            .FirstOrDefaultAsync(mp => mp.Id == id);

        if (mealPlan == null)
            return false;

        _context.MealPlans.Remove(mealPlan);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<MealPlanDto>> GetPatientMealPlansAsync(int patientId)
    {
        return await _context.MealPlans
            .Include(mp => mp.Patient)
            .Where(mp => mp.PatientId == patientId)
            .OrderByDescending(mp => mp.CreatedAt)
            .Select(mp => ToDto(mp))
            .ToListAsync();
    }

    public async Task<MealPlanDto?> GetActiveMealPlanAsync(int patientId)
    {
        var mealPlan = await _context.MealPlans
            .Include(mp => mp.Patient)
            .Where(mp =>
                mp.PatientId == patientId &&
                mp.IsActive)
            .OrderByDescending(mp => mp.CreatedAt)
            .FirstOrDefaultAsync();

        if (mealPlan == null)
            return null;

        return ToDto(mealPlan);
    }

    public async Task<bool> ActivateAsync(int id)
    {
        var plan = await _context.MealPlans
            .FirstOrDefaultAsync(mp => mp.Id == id);

        if (plan == null)
            return false;

        var patientPlans = await _context.MealPlans
            .Where(mp =>
                mp.PatientId == plan.PatientId)
            .ToListAsync();

        foreach (var mealPlan in patientPlans)
        {
            mealPlan.IsActive = false;
        }

        plan.IsActive = true;

        await _context.SaveChangesAsync();

        return true;
    }

    private static MealPlanDto ToDto(MealPlan mealPlan)
    {
        return new MealPlanDto
        {
            Id = mealPlan.Id,
            PatientId = mealPlan.PatientId,
            PatientName =
                mealPlan.Patient == null
                    ? string.Empty
                    : $"{mealPlan.Patient.Name} {mealPlan.Patient.Surname}",
            Title = mealPlan.Title,
            Content = mealPlan.Content,
            IsActive = mealPlan.IsActive,
            CreatedAt = mealPlan.CreatedAt
        };
    }
}