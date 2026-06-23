namespace Api.Models;

public class WorkoutTemplateExercise : BaseEntity
{
    public int WorkoutTemplateId { get; set; }
    public WorkoutTemplate? Template { get; set; }
    public required string Name { get; set; }
    public int TargetSets { get; set; }
    public int TargetReps { get; set; }
    public decimal? TargetWeight { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }
    public int SortOrder { get; set; }
}
