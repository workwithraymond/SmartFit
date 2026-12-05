using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartFit.API.Data;

namespace SmartFit.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExercisesController : ControllerBase
{
    private readonly SmartFitDbContext _context;

    public ExercisesController(SmartFitDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetExercises(
        [FromQuery] string? search = null,
        [FromQuery] string? muscleGroup = null,
        [FromQuery] string? workoutLocation = null)
    {
        var query = _context.Exercises
            .AsNoTracking()
            .Where(e => e.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(e =>
                e.Name.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(muscleGroup))
        {
            query = query.Where(e =>
                e.MuscleGroup == muscleGroup);
        }

        if (!string.IsNullOrWhiteSpace(workoutLocation))
        {
            query = query.Where(e =>
                e.WorkoutLocation == workoutLocation ||
                e.WorkoutLocation == "Both");
        }

        var exercises = await query
            .OrderBy(e => e.MuscleGroup)
            .ThenBy(e => e.Name)
            .Select(e => new
            {
                e.Id,
                e.Name,
                e.MuscleGroup,
                e.Equipment,
                e.WorkoutLocation,
                e.Description,

                Videos = _context.ExerciseVideos
                    .Where(v => v.ExerciseId == e.Id)
                    .OrderBy(v => v.Id)
                    .Select(v => new
                    {
                        v.Id,
                        v.Title,
                        v.YouTubeVideoId,
                        v.DurationSeconds,
                        v.StartSeconds
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(exercises);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetExercise(int id)
    {
        var exercise = await _context.Exercises
            .AsNoTracking()
            .Where(e => e.Id == id && e.IsActive)
            .Select(e => new
            {
                e.Id,
                e.Name,
                e.MuscleGroup,
                e.Equipment,
                e.WorkoutLocation,
                e.Description,

                Videos = _context.ExerciseVideos
                    .Where(v => v.ExerciseId == e.Id)
                    .OrderBy(v => v.Id)
                    .Select(v => new
                    {
                        v.Id,
                        v.Title,
                        v.YouTubeVideoId,
                        v.DurationSeconds,
                        v.StartSeconds
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (exercise == null)
        {
            return NotFound();
        }

        return Ok(exercise);
    }
}