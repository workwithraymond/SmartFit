namespace SmartFit.API.Models;

public class ExerciseVideo
{
    public int Id { get; set; }

    public int ExerciseId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string YouTubeVideoId { get; set; } = string.Empty;

    public int? DurationSeconds { get; set; }

    public int StartSeconds { get; set; } = 0;

    public Exercise Exercise { get; set; } = null!;
}