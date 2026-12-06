using Microsoft.AspNetCore.Mvc;
using SmartFit.API.Data;
using SmartFit.API.Models;
using SmartFit.API.Services;

namespace SmartFit.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutsController : ControllerBase
{
    private readonly WorkoutPlanService _workoutPlanService;
private readonly SmartFitDbContext _context;

public WorkoutsController(
    WorkoutPlanService workoutPlanService,
    SmartFitDbContext context)
{
    _workoutPlanService = workoutPlanService;
    _context = context;
}

    [HttpPost("generate")]
    public IActionResult GenerateWorkoutPlan(
        [FromBody] FitnessProfile fitnessProfile)
    {
        if (fitnessProfile.TrainingDays < 1 ||
            fitnessProfile.TrainingDays > 7)
        {
            return BadRequest("Training days must be between 1 and 7.");
        }

        var workoutPlan =
            _workoutPlanService.GenerateWorkoutPlan(fitnessProfile);

        return Ok(new
        {
            workoutPlan = workoutPlan
        });
    }
        [HttpPost("save")]
    public async Task<IActionResult> SaveWorkoutPlan(
        [FromBody] FitnessProfile fitnessProfile)
    {
        if (fitnessProfile.TrainingDays < 1 ||
            fitnessProfile.TrainingDays > 7)
        {
            return BadRequest(
                "Training days must be between 1 and 7.");
        }

        var generatedPlan =
            _workoutPlanService.GenerateWorkoutPlan(fitnessProfile);

        fitnessProfile.Id = 0;

        var workoutPlan = new WorkoutPlan
        {
            FitnessProfile = fitnessProfile,
            Title = $"{fitnessProfile.TrainingDays}-Day {fitnessProfile.FitnessGoal} Workout Plan",
            PlanContent = generatedPlan,
            CreatedAt = DateTime.UtcNow
        };

        _context.FitnessProfiles.Add(fitnessProfile);
        _context.WorkoutPlans.Add(workoutPlan);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            fitnessProfileId = fitnessProfile.Id,
            workoutPlanId = workoutPlan.Id,
            workoutPlan = generatedPlan
        });
    }
}