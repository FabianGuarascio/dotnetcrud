using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("notifications")]
public class NotificationsController : ControllerBase
{
  private readonly NotificationsDbContext _db;
  private readonly IConfiguration _configuration;

  public NotificationsController(NotificationsDbContext db, IConfiguration configuration)
  {
    _db = db;
    _configuration = configuration;
  }

  [HttpPost]
  public async Task<ActionResult<Notification>> Create(CreateNotificationRequest request, [FromHeader(Name = "X-Internal-Key")] string? internalKey)
  {
    if (internalKey != _configuration["InternalApiKey"])
      return Unauthorized();

    var notification = new Notification
    {
      Type = request.Type,
      Message = request.Message,
      MovieId = request.MovieId
    };

    _db.Notifications.Add(notification);
    await _db.SaveChangesAsync();

    return Ok(notification);
  }

  [HttpGet]
  public async Task<ActionResult<List<Notification>>> GetAll()
  {
    return await _db.Notifications
        .OrderByDescending(n => n.CreatedAt)
        .ToListAsync();
  }
}
