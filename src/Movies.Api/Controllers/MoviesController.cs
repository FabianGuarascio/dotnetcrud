using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("movies")]
public class MoviesController : ControllerBase
{
  private readonly ApplicationDbContext _db;
  private readonly IConfiguration _configuration;
  private readonly IHttpClientFactory _httpClientFactory;
  public MoviesController(ApplicationDbContext db, IConfiguration configuration, IHttpClientFactory httpClientFactory)
  {
    _db = db;
    _configuration = configuration;
    _httpClientFactory = httpClientFactory;
  }

  [HttpGet]
  public async Task<ActionResult<List<Movie>>> GetAll()
  {
    return await _db.Movies.ToListAsync();
  }

  [HttpGet("{id}")]
  public async Task<ActionResult<Movie>> GetById(int id)
  {
    var movie = await _db.Movies.FindAsync(id);
    return movie is null ? NotFound() : Ok(movie);
  }

  [HttpPost]
  [Authorize]
  public async Task<ActionResult<Movie>> Create(CreateMovieRequest request)
  {
    var movie = new Movie
    {
      Name = request.Name,
      Year = request.Year,
      Description = request.Description,
      ImageUrl = request.ImageUrl
    };

    _db.Movies.Add(movie);
    await _db.SaveChangesAsync();
    var notificationsClient = _httpClientFactory.CreateClient("NotificationsApi");
    await notificationsClient.PostAsJsonAsync("notifications", new
    {
      type = "MovieCreated",
      message = $"Movie \"{movie.Name}\" was created",
      movieId = movie.Id
    });

    return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
  }

  [HttpPut("{id}")]
  [Authorize]
  public async Task<IActionResult> Update(int id, UpdateMovieRequest request)
  {
    var movie = await _db.Movies.FindAsync(id);
    if (movie is null) return NotFound();

    movie.Name = request.Name;
    movie.Year = request.Year;
    movie.Description = request.Description;
    movie.ImageUrl = request.ImageUrl;

    await _db.SaveChangesAsync();
    return NoContent();
  }

  [HttpDelete("{id}")]
  [Authorize]
  public async Task<IActionResult> Delete(int id)
  {
    var movie = await _db.Movies.FindAsync(id);
    if (movie is null) return NotFound();

    _db.Movies.Remove(movie);
    await _db.SaveChangesAsync();
    return NoContent();
  }

  [HttpPatch("{id}/rating")]
  public async Task<IActionResult> UpdateRating(int id, UpdateRatingRequest request, [FromHeader(Name = "X-Internal-Key")] string? internalKey)
  {
    if (internalKey != _configuration["InternalApiKey"])
      return Unauthorized();

    var movie = await _db.Movies.FindAsync(id);
    if (movie is null) return NotFound();

    movie.Rating = request.Rating;
    await _db.SaveChangesAsync();
    return NoContent();
  }
}
