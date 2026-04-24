using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer>  Customers => Set<Customer>();
    public DbSet<Order>     Orders    => Set<Order>();
    public DbSet<TaskItem>  Tasks     => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed sample data
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Ramesh Kumar", Phone = "9876543210", Address = "MG Road, Pune" },
            new Customer { Id = 2, Name = "Priya Shah",   Phone = "9123456780", Address = "Kothrud, Pune" }
        );
        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, CustomerId = 1, Description = "Website Design", Amount = 15000, Status = "Pending" },
            new Order { Id = 2, CustomerId = 2, Description = "Logo Design",    Amount = 3500,  Status = "Completed" }
        );
        modelBuilder.Entity<TaskItem>().HasData(
            new TaskItem { Id = 1, Title = "Follow up with Ramesh", Status = "Todo",       DueDate = DateTime.Today.AddDays(2) },
            new TaskItem { Id = 2, Title = "Send invoice to Priya",  Status = "InProgress", DueDate = DateTime.Today }
        );
    }
}