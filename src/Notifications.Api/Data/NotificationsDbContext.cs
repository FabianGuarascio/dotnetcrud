using Microsoft.EntityFrameworkCore;

public class NotificationsDbContext : DbContext
{
  public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options)
      : base(options)
  {
  }

  public DbSet<Notification> Notifications { get; set; }
}
