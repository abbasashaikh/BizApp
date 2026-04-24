using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;
    public TasksController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status)
    {
        var q = _db.Tasks.AsQueryable();
        if (!string.IsNullOrEmpty(status))
            q = q.Where(t => t.Status == status);
        return Ok(await q.OrderByDescending(t => t.CreatedAt).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TaskItem t)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        t.CreatedAt = DateTime.UtcNow;
        _db.Tasks.Add(t);
        await _db.SaveChangesAsync();
        return Created($"/api/tasks/{t.Id}", t);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskItem u)
    {
        var t = await _db.Tasks.FindAsync(id);
        if (t is null) return NotFound();
        t.Title   = u.Title;
        t.Notes   = u.Notes;
        t.Status  = u.Status;
        t.DueDate = u.DueDate;
        await _db.SaveChangesAsync();
        return Ok(t);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _db.Tasks.FindAsync(id);
        if (t is null) return NotFound();
        _db.Tasks.Remove(t);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}