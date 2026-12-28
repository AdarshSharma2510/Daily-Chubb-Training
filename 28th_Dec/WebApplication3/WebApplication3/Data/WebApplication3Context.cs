using Microsoft.EntityFrameworkCore;

public class WebApplication3Context(DbContextOptions<WebApplication3Context> options) : DbContext(options)
{
    public DbSet<WebApplication3.Models.Student> Student { get; set; } = default!;
}
