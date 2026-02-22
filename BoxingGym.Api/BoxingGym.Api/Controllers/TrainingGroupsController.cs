using BoxingGym.Api.Contracts.Groups;
using BoxingGym.Api.Domain;
using BoxingGym.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingGroupsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TrainingGroupsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainingGroupDto>>> GetGroups()
    {
        var groups = await _db.TrainingGroups
            .AsNoTracking()
            .Include(g => g.Coach)
            .OrderBy(g => g.Name)
            .Select(g => new TrainingGroupDto
            {
                Id = g.Id,
                Name = g.Name,
                CoachId = g.CoachId,
                CoachName = g.Coach.FullName,
                Capacity = g.Capacity,
                ScheduleDescription = g.ScheduleDescription
            })
            .ToListAsync();

        return Ok(groups);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TrainingGroupDto>> GetGroup(Guid id)
    {
        var group = await _db.TrainingGroups
            .AsNoTracking()
            .Include(g => g.Coach)
            .Where(g => g.Id == id)
            .Select(g => new TrainingGroupDto
            {
                Id = g.Id,
                Name = g.Name,
                CoachId = g.CoachId,
                CoachName = g.Coach.FullName,
                Capacity = g.Capacity,
                ScheduleDescription = g.ScheduleDescription
            })
            .FirstOrDefaultAsync();

        if (group == null)
            return NotFound();

        return Ok(group);
    }

    [HttpPost]
    public async Task<ActionResult<TrainingGroupDto>> CreateGroup(CreateTrainingGroupRequest request)
    {
        // можно проверить, что тренер существует
        var coachExists = await _db.Coaches.AnyAsync(c => c.Id == request.CoachId);
        if (!coachExists)
            return BadRequest(new { error = "Coach not found" });

        var group = new TrainingGroup
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            CoachId = request.CoachId,
            Capacity = request.Capacity,
            ScheduleDescription = request.ScheduleDescription
        };

        _db.TrainingGroups.Add(group);
        await _db.SaveChangesAsync();

        var coach = await _db.Coaches.FindAsync(request.CoachId);

        var dto = new TrainingGroupDto
        {
            Id = group.Id,
            Name = group.Name,
            CoachId = group.CoachId,
            CoachName = coach!.FullName,
            Capacity = group.Capacity,
            ScheduleDescription = group.ScheduleDescription
        };

        return CreatedAtAction(nameof(GetGroup), new { id = group.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateGroup(Guid id, UpdateTrainingGroupRequest request)
    {
        var group = await _db.TrainingGroups.FindAsync(id);
        if (group == null)
            return NotFound();

        var coachExists = await _db.Coaches.AnyAsync(c => c.Id == request.CoachId);
        if (!coachExists)
            return BadRequest(new { error = "Coach not found" });

        group.Name = request.Name;
        group.CoachId = request.CoachId;
        group.Capacity = request.Capacity;
        group.ScheduleDescription = request.ScheduleDescription;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteGroup(Guid id)
    {
        var group = await _db.TrainingGroups.FindAsync(id);
        if (group == null)
            return NotFound();

        _db.TrainingGroups.Remove(group);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
