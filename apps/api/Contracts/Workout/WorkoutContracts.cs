namespace Api.Contracts.Workout;

public record WorkoutTemplateExerciseDto(
    string Name,
    int TargetSets,
    int TargetReps,
    decimal? TargetWeight,
    int? RestSeconds,
    string? Notes,
    int SortOrder,
    int? Id = null);

public record CreateWorkoutTemplateRequest(
    string Name,
    string? Description,
    string? Notes,
    IReadOnlyList<WorkoutTemplateExerciseDto> Exercises);

public record WorkoutTemplateExerciseResponse(
    int Id,
    string Name,
    int TargetSets,
    int TargetReps,
    decimal? TargetWeight,
    int? RestSeconds,
    string? Notes,
    int SortOrder);

public record WorkoutTemplateResponse(
    int Id,
    string Name,
    string? Description,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<WorkoutTemplateExerciseResponse> Exercises);

public record WorkoutTemplateListItem(
    int Id,
    string Name,
    string? Description,
    int ExerciseCount,
    DateTime CreatedAt);

public record WorkoutPlanTemplateAssignment(int TemplateId, int SortOrder);

public record CreateWorkoutPlanRequest(
    string Name,
    string? Description,
    string? Notes,
    int GoalWorkoutsPerWeek,
    int DurationWeeks,
    DateOnly? StartDate,
    IReadOnlyList<WorkoutPlanTemplateAssignment> Templates);

public record WorkoutPlanTemplateSummary(
    int TemplateId,
    string TemplateName,
    int SortOrder);

public record WorkoutPlanResponse(
    int Id,
    string Name,
    string? Description,
    string? Notes,
    int GoalWorkoutsPerWeek,
    int DurationWeeks,
    DateOnly? StartDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<WorkoutPlanTemplateSummary> Templates);

public record WorkoutPlanListItem(
    int Id,
    string Name,
    int GoalWorkoutsPerWeek,
    int DurationWeeks,
    DateOnly? StartDate,
    int TemplateCount);

public record StartWorkoutSessionRequest(int PlanId, int TemplateId);

public record WorkoutSessionExerciseUpdateDto(
    int Id,
    int ActualSets,
    int ActualReps,
    decimal? ActualWeight,
    bool Completed,
    string? Notes);

public record UpdateWorkoutSessionRequest(
    string? Notes,
    IReadOnlyList<WorkoutSessionExerciseUpdateDto> Exercises);

public record CompleteWorkoutSessionRequest(int? DurationSeconds, string? Notes);

public record WorkoutSessionExerciseResponse(
    int Id,
    string ExerciseName,
    int TargetSets,
    int TargetReps,
    decimal? TargetWeight,
    int ActualSets,
    int ActualReps,
    decimal? ActualWeight,
    bool GoalHit,
    bool Completed,
    string? Notes,
    int SortOrder);

public record WorkoutSessionResponse(
    int Id,
    int WorkoutPlanId,
    string PlanName,
    int WorkoutTemplateId,
    string TemplateName,
    int Status,
    DateTime StartedAt,
    DateTime? CompletedAt,
    int? DurationSeconds,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<WorkoutSessionExerciseResponse> Exercises);
