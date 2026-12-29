using Microsoft.EntityFrameworkCore;

public class WebApplication4Context(DbContextOptions<WebApplication4Context> options) : DbContext(options)
{
    public DbSet<WebApplication4.Models.Student> Student { get; set; } = default!;
    public DbSet<WebApplication4.Models.Course> Courses { get; set; }
}
