namespace Api.Models;

public class WorkoutPlanTemplate
{
    public int WorkoutPlanId { get; set; }
    public WorkoutPlan? Plan { get; set; }
    public int WorkoutTemplateId { get; set; }
    public WorkoutTemplate? Template { get; set; }
    public int SortOrder { get; set; }
}
