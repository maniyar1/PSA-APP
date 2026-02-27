using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public required DbSet<Person> People { get; set; }                    
    public required DbSet<Organization> Organizations { get; set; }                    
}
