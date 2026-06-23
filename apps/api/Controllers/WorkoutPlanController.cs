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
public class WorkoutPlanController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkoutPlanListItem>>> GetAll()
    {
        var plans = await context.WorkoutPlans
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new WorkoutPlanListItem(
                p.Id,
                p.Name,
                p.GoalWorkoutsPerWeek,
                p.DurationWeeks,
                p.StartDate,
                p.PlanTemplates.Count))
            .ToListAsync();

        return Ok(plans);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutPlanResponse>> GetById(int id)
    {
        var plan = await context.WorkoutPlans
            .AsNoTracking()
            .Include(p => p.PlanTemplates)
                .ThenInclude(pt => pt.Template)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (plan is null)
            return NotFound();

        return Ok(MapPlan(plan));
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutPlanResponse>> Create(CreateWorkoutPlanRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Name is required.");

        var validation = await ValidateTemplateAssignments(request.Templates);
        if (validation is not null)
            return BadRequest(validation);

        var plan = new WorkoutPlan
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Notes = request.Notes?.Trim(),
            GoalWorkoutsPerWeek = request.GoalWorkoutsPerWeek,
            DurationWeeks = request.DurationWeeks,
            StartDate = request.StartDate,
            PlanTemplates = request.Templates
                .Select((t, index) => new WorkoutPlanTemplate
                {
                    WorkoutTemplateId = t.TemplateId,
                    SortOrder = t.SortOrder >= 0 ? t.SortOrder : index
                })
                .ToList()
        };

        context.WorkoutPlans.Add(plan);
        await context.SaveChangesAsync();

        await context.Entry(plan)
            .Collection(p => p.PlanTemplates)
            .Query()
            .Include(pt => pt.Template)
            .LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = plan.Id }, MapPlan(plan));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutPlanResponse>> Update(int id, CreateWorkoutPlanRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Name is required.");

        var plan = await context.WorkoutPlans
            .Include(p => p.PlanTemplates)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (plan is null)
            return NotFound();

        var validation = await ValidateTemplateAssignments(request.Templates);
        if (validation is not null)
            return BadRequest(validation);

        plan.Name = request.Name.Trim();
        plan.Description = request.Description?.Trim();
        plan.Notes = request.Notes?.Trim();
        plan.GoalWorkoutsPerWeek = request.GoalWorkoutsPerWeek;
        plan.DurationWeeks = request.DurationWeeks;
        plan.StartDate = request.StartDate;

        context.WorkoutPlanTemplates.RemoveRange(plan.PlanTemplates);
        plan.PlanTemplates = request.Templates
            .Select((t, index) => new WorkoutPlanTemplate
            {
                WorkoutPlanId = plan.Id,
                WorkoutTemplateId = t.TemplateId,
                SortOrder = t.SortOrder >= 0 ? t.SortOrder : index
            })
            .ToList();

        await context.SaveChangesAsync();

        await context.Entry(plan)
            .Collection(p => p.PlanTemplates)
            .Query()
            .Include(pt => pt.Template)
            .LoadAsync();

        return Ok(MapPlan(plan));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var plan = await context.WorkoutPlans.FindAsync(id);
        if (plan is null)
            return NotFound();

        var hasSessions = await context.WorkoutSessions.AnyAsync(s => s.WorkoutPlanId == id);
        if (hasSessions)
            return BadRequest("Plan has workout sessions and cannot be deleted.");

        context.WorkoutPlans.Remove(plan);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> ValidateTemplateAssignments(IReadOnlyList<WorkoutPlanTemplateAssignment> templates)
    {
        if (templates.Count == 0)
            return "At least one template must be assigned.";

        var templateIds = templates.Select(t => t.TemplateId).Distinct().ToList();
        var existingCount = await context.WorkoutTemplates.CountAsync(t => templateIds.Contains(t.Id));
        if (existingCount != templateIds.Count)
            return "One or more templates do not exist.";

        return null;
    }

    private static WorkoutPlanResponse MapPlan(WorkoutPlan plan) =>
        new(
            plan.Id,
            plan.Name,
            plan.Description,
            plan.Notes,
            plan.GoalWorkoutsPerWeek,
            plan.DurationWeeks,
            plan.StartDate,
            plan.CreatedAt,
            plan.UpdatedAt,
            plan.PlanTemplates
                .OrderBy(pt => pt.SortOrder)
                .Select(pt => new WorkoutPlanTemplateSummary(
                    pt.WorkoutTemplateId,
                    pt.Template?.Name ?? string.Empty,
                    pt.SortOrder))
                .ToList());
}
