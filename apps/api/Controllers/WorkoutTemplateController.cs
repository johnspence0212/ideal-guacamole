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
public class WorkoutTemplateController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkoutTemplateListItem>>> GetAll()
    {
        var templates = await context.WorkoutTemplates
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new WorkoutTemplateListItem(
                t.Id,
                t.Name,
                t.Description,
                t.Exercises.Count,
                t.CreatedAt))
            .ToListAsync();

        return Ok(templates);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutTemplateResponse>> GetById(int id)
    {
        var template = await context.WorkoutTemplates
            .AsNoTracking()
            .Include(t => t.Exercises.OrderBy(e => e.SortOrder))
            .FirstOrDefaultAsync(t => t.Id == id);

        if (template is null)
            return NotFound();

        return Ok(MapTemplate(template));
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutTemplateResponse>> Create(CreateWorkoutTemplateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Name is required.");

        var template = new WorkoutTemplate
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Notes = request.Notes?.Trim(),
            Exercises = request.Exercises.Select((e, index) => MapExerciseDto(e, index)).ToList()
        };

        context.WorkoutTemplates.Add(template);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = template.Id }, MapTemplate(template));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutTemplateResponse>> Update(int id, CreateWorkoutTemplateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Name is required.");

        var template = await context.WorkoutTemplates
            .Include(t => t.Exercises)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (template is null)
            return NotFound();

        template.Name = request.Name.Trim();
        template.Description = request.Description?.Trim();
        template.Notes = request.Notes?.Trim();

        context.WorkoutTemplateExercises.RemoveRange(template.Exercises);
        template.Exercises = request.Exercises.Select((e, index) => MapExerciseDto(e, index)).ToList();

        await context.SaveChangesAsync();

        return Ok(MapTemplate(template));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var template = await context.WorkoutTemplates.FindAsync(id);
        if (template is null)
            return NotFound();

        var inUse = await context.WorkoutPlanTemplates.AnyAsync(pt => pt.WorkoutTemplateId == id)
            || await context.WorkoutSessions.AnyAsync(s => s.WorkoutTemplateId == id);

        if (inUse)
            return BadRequest("Template is assigned to a plan or used in a session and cannot be deleted.");

        context.WorkoutTemplates.Remove(template);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static WorkoutTemplateExercise MapExerciseDto(WorkoutTemplateExerciseDto dto, int index) =>
        new()
        {
            Name = dto.Name.Trim(),
            TargetSets = dto.TargetSets,
            TargetReps = dto.TargetReps,
            TargetWeight = dto.TargetWeight,
            RestSeconds = dto.RestSeconds,
            Notes = dto.Notes?.Trim(),
            SortOrder = dto.SortOrder >= 0 ? dto.SortOrder : index
        };

    private static WorkoutTemplateResponse MapTemplate(WorkoutTemplate template) =>
        new(
            template.Id,
            template.Name,
            template.Description,
            template.Notes,
            template.CreatedAt,
            template.UpdatedAt,
            template.Exercises
                .OrderBy(e => e.SortOrder)
                .Select(e => new WorkoutTemplateExerciseResponse(
                    e.Id,
                    e.Name,
                    e.TargetSets,
                    e.TargetReps,
                    e.TargetWeight,
                    e.RestSeconds,
                    e.Notes,
                    e.SortOrder))
                .ToList());
}
