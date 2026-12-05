namespace SmartFit.API.Models;

public class WorkoutPlan
{
    public int Id { get; set; }

    public int FitnessProfileId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string PlanContent { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public FitnessProfile FitnessProfile { get; set; } = null!;
}