namespace Api.Models;

public class WorkoutSessionExercise : BaseEntity
{
    public int WorkoutSessionId { get; set; }
    public WorkoutSession? Session { get; set; }
    public required string ExerciseName { get; set; }
    public int TargetSets { get; set; }
    public int TargetReps { get; set; }
    public decimal? TargetWeight { get; set; }
    public int ActualSets { get; set; }
    public int ActualReps { get; set; }
    public decimal? ActualWeight { get; set; }
    public bool GoalHit { get; set; }
    public bool Completed { get; set; }
    public string? Notes { get; set; }
    public int SortOrder { get; set; }
}
