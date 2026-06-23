namespace Api.Models;

public class WorkoutTemplate : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }

    public ICollection<WorkoutTemplateExercise> Exercises { get; set; } = [];
    public ICollection<WorkoutPlanTemplate> PlanTemplates { get; set; } = [];
}
