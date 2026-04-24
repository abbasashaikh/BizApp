using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status)
    {
        var q = _db.Orders.Include(o => o.Customer).AsQueryable();
        if (!string.IsNullOrEmpty(status))
            q = q.Where(o => o.Status == status);
        return Ok(await q.OrderByDescending(o => o.CreatedAt).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Order o)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        o.CreatedAt = DateTime.UtcNow;
        _db.Orders.Add(o);
        await _db.SaveChangesAsync();
        // Re-fetch with customer
        await _db.Entry(o).Reference(x => x.Customer).LoadAsync();
        return Created($"/api/orders/{o.Id}", o);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Order u)
    {
        var o = await _db.Orders.FindAsync(id);
        if (o is null) return NotFound();
        o.Description = u.Description;
        o.Amount      = u.Amount;
        o.Status      = u.Status;
        o.CustomerId  = u.CustomerId;
        await _db.SaveChangesAsync();
        return Ok(o);
    }
 [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var o = await _db.Orders.FindAsync(id);
        if (o is null) return NotFound();
        _db.Orders.Remove(o);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}