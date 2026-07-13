using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("movies/{movieId}/ratings")]
public class RatingsController : ControllerBase
{
  private readonly RatingsDbContext _db;
  private readonly IHttpClientFactory _httpClientFactory;

  public RatingsController(RatingsDbContext db, IHttpClientFactory httpClientFactory)
  {
    _db = db;
    _httpClientFactory = httpClientFactory;
  }

  [HttpPost]
  [Authorize]
  public async Task<IActionResult> Create(int movieId, CreateRatingRequest request)
  {
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    var rating = new Rating
    {
      MovieId = movieId,
      UserId = userId,
      Score = request.Score
    };
    _db.Ratings.Add(rating);
    await _db.SaveChangesAsync();

    var average = await _db.Ratings
        .Where(r => r.MovieId == movieId)
        .AverageAsync(r => r.Score);

    var moviesClient = _httpClientFactory.CreateClient("MoviesApi");
    await moviesClient.PatchAsJsonAsync($"movies/{movieId}/rating", new { rating = average });

    var notificationsClient = _httpClientFactory.CreateClient("NotificationsApi");
    await notificationsClient.PostAsJsonAsync("notifications", new
    {
      type = "MovieRated",
      message = $"Movie {movieId} rated {request.Score}",
      movieId
    });

    return Ok(new { rating, average });
  }

  [HttpGet]
  public async Task<ActionResult<List<Rating>>> GetForMovie(int movieId)
  {
    var ratings = await _db.Ratings
        .Where(r => r.MovieId == movieId)
        .ToListAsync();

    return Ok(ratings);
  }
}
