using Api.Contracts.Workout;
using Api.Data;
using Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkoutSessionController(AppDbContext context) : ControllerBase
{
    [HttpPost("start")]
    public async Task<ActionResult<WorkoutSessionResponse>> Start(StartWorkoutSessionRequest request)
    {
        var planTemplate = await context.WorkoutPlanTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(pt =>
                pt.WorkoutPlanId == request.PlanId && pt.WorkoutTemplateId == request.TemplateId);

        if (planTemplate is null)
            return BadRequest("Template is not assigned to the selected plan.");

        var template = await context.WorkoutTemplates
            .Include(t => t.Exercises.OrderBy(e => e.SortOrder))
            .FirstOrDefaultAsync(t => t.Id == request.TemplateId);

        if (template is null)
            return BadRequest("Template not found.");

        var session = new WorkoutSession
        {
            WorkoutPlanId = request.PlanId,
            WorkoutTemplateId = request.TemplateId,
            Status = WorkoutStatus.Active,
            StartedAt = DateTime.UtcNow,
            Exercises = template.Exercises.Select(e => new WorkoutSessionExercise
            {
                ExerciseName = e.Name,
                TargetSets = e.TargetSets,
                TargetReps = e.TargetReps,
                TargetWeight = e.TargetWeight,
                ActualSets = 0,
                ActualReps = 0,
                ActualWeight = null,
                GoalHit = false,
                Completed = false,
                Notes = null,
                SortOrder = e.SortOrder
            }).ToList()
        };

        context.WorkoutSessions.Add(session);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = session.Id }, await LoadSessionResponse(session.Id));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutSessionResponse>> GetById(int id)
    {
        var response = await LoadSessionResponse(id);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpGet("active")]
    public async Task<ActionResult<WorkoutSessionResponse>> GetActive()
    {
        var sessionId = await context.WorkoutSessions
            .AsNoTracking()
            .Where(s => s.Status == WorkoutStatus.Active)
            .OrderByDescending(s => s.StartedAt)
            .Select(s => s.Id)
            .FirstOrDefaultAsync();

        if (sessionId == 0)
            return NotFound();

        var response = await LoadSessionResponse(sessionId);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpGet("completed")]
    public async Task<ActionResult<IEnumerable<WorkoutSessionResponse>>> GetCompleted()
    {
        var sessions = await context.WorkoutSessions
            .AsNoTracking()
            .Where(s => s.Status == WorkoutStatus.Completed)
            .OrderByDescending(s => s.CompletedAt)
            .Select(s => s.Id)
            .ToListAsync();

        var responses = new List<WorkoutSessionResponse>();
        foreach (var sessionId in sessions)
        {
            var response = await LoadSessionResponse(sessionId);
            if (response is not null)
                responses.Add(response);
        }

        return Ok(responses);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutSessionResponse>> Update(int id, UpdateWorkoutSessionRequest request)
    {
        var session = await context.WorkoutSessions
            .Include(s => s.Exercises)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session is null)
            return NotFound();

        if (session.Status != WorkoutStatus.Active)
            return BadRequest("Only active sessions can be updated.");

        session.Notes = request.Notes?.Trim();

        foreach (var update in request.Exercises)
        {
            var exercise = session.Exercises.FirstOrDefault(e => e.Id == update.Id);
            if (exercise is null)
                continue;

            exercise.ActualSets = update.ActualSets;
            exercise.ActualReps = update.ActualReps;
            exercise.ActualWeight = update.ActualWeight;
            exercise.Completed = update.Completed;
            exercise.Notes = update.Notes?.Trim();
            exercise.GoalHit = ComputeGoalHit(exercise);
        }

        await context.SaveChangesAsync();

        return Ok(await LoadSessionResponse(id));
    }

    [HttpPost("{id:int}/complete")]
    public async Task<ActionResult<WorkoutSessionResponse>> Complete(int id, CompleteWorkoutSessionRequest request)
    {
        var session = await context.WorkoutSessions
            .Include(s => s.Exercises)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session is null)
            return NotFound();

        if (session.Status != WorkoutStatus.Active)
            return BadRequest("Only active sessions can be completed.");

        var completedAt = DateTime.UtcNow;
        session.Status = WorkoutStatus.Completed;
        session.CompletedAt = completedAt;
        session.DurationSeconds = request.DurationSeconds
            ?? (int)Math.Max(0, (completedAt - session.StartedAt).TotalSeconds);

        if (request.Notes is not null)
            session.Notes = request.Notes.Trim();

        foreach (var exercise in session.Exercises)
            exercise.GoalHit = ComputeGoalHit(exercise);

        await context.SaveChangesAsync();

        return Ok(await LoadSessionResponse(id));
    }

    [HttpPost("{id:int}/abandon")]
    public async Task<ActionResult<WorkoutSessionResponse>> Abandon(int id)
    {
        var session = await context.WorkoutSessions.FindAsync(id);
        if (session is null)
            return NotFound();

        if (session.Status != WorkoutStatus.Active)
            return BadRequest("Only active sessions can be abandoned.");

        session.Status = WorkoutStatus.Abandoned;
        session.CompletedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return Ok(await LoadSessionResponse(id));
    }

    private static bool ComputeGoalHit(WorkoutSessionExercise exercise) =>
        exercise.Completed
        && exercise.ActualSets >= exercise.TargetSets
        && exercise.ActualReps >= exercise.TargetReps
        && (exercise.TargetWeight is null || (exercise.ActualWeight ?? 0) >= exercise.TargetWeight);

    private async Task<WorkoutSessionResponse?> LoadSessionResponse(int id)
    {
        var session = await context.WorkoutSessions
            .AsNoTracking()
            .Include(s => s.Plan)
            .Include(s => s.Template)
            .Include(s => s.Exercises.OrderBy(e => e.SortOrder))
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session is null)
            return null;

        return new WorkoutSessionResponse(
            session.Id,
            session.WorkoutPlanId,
            session.Plan?.Name ?? string.Empty,
            session.WorkoutTemplateId,
            session.Template?.Name ?? string.Empty,
            (int)session.Status,
            session.StartedAt,
            session.CompletedAt,
            session.DurationSeconds,
            session.Notes,
            session.CreatedAt,
            session.UpdatedAt,
            session.Exercises.Select(e => new WorkoutSessionExerciseResponse(
                e.Id,
                e.ExerciseName,
                e.TargetSets,
                e.TargetReps,
                e.TargetWeight,
                e.ActualSets,
                e.ActualReps,
                e.ActualWeight,
                e.GoalHit,
                e.Completed,
                e.Notes,
                e.SortOrder)).ToList());
    }
}
