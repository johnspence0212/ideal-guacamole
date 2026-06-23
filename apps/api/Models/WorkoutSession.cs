namespace Api.Models;

public class WorkoutSession : BaseEntity
{
    public int WorkoutPlanId { get; set; }
    public WorkoutPlan? Plan { get; set; }
    public int WorkoutTemplateId { get; set; }
    public WorkoutTemplate? Template { get; set; }
    public WorkoutStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int? DurationSeconds { get; set; }
    public string? Notes { get; set; }

    public ICollection<WorkoutSessionExercise> Exercises { get; set; } = [];
}
