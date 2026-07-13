using Microsoft.EntityFrameworkCore;


public class RatingsDbContext : DbContext
{
  public RatingsDbContext(DbContextOptions<RatingsDbContext> options) : base(options) { }

  public DbSet<Rating> Ratings => Set<Rating>();
}
