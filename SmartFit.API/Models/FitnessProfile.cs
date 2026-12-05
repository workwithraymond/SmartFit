namespace SmartFit.API.Models;

public class FitnessProfile
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public double Weight { get; set; }

    public int HeightFeet { get; set; }

    public int HeightInches { get; set; }

    public int TrainingDays { get; set; }

    public string FitnessGoal { get; set; } = string.Empty;

    public string ExperienceLevel { get; set; } = string.Empty;

    public string WorkoutLocation { get; set; } = string.Empty;

    public string ActivityLevel { get; set; } = string.Empty;
}