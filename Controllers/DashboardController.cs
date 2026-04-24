using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(new
        {
            totalCustomers  = await _db.Customers.CountAsync(),
            totalOrders     = await _db.Orders.CountAsync(),
            pendingOrders   = await _db.Orders.CountAsync(o => o.Status == "Pending"),
            completedOrders = await _db.Orders.CountAsync(o => o.Status == "Completed"),
            pendingTasks    = await _db.Tasks.CountAsync(t => t.Status != "Done"),
            totalRevenue    = await _db.Orders
                                .Where(o => o.Status == "Completed")
                                .SumAsync(o => (decimal?)o.Amount) ?? 0
        });
    }
}