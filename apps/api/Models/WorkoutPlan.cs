namespace Api.Models;

public class WorkoutPlan : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public int GoalWorkoutsPerWeek { get; set; }
    public int DurationWeeks { get; set; }
    public DateOnly? StartDate { get; set; }

    public ICollection<WorkoutPlanTemplate> PlanTemplates { get; set; } = [];
    public ICollection<WorkoutSession> Sessions { get; set; } = [];
}
