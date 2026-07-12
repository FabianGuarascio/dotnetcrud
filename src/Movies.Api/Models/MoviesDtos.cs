public record CreateMovieRequest(string Name, int Year, string Description, string? ImageUrl);
public record UpdateMovieRequest(string Name, int Year, string Description, string? ImageUrl);
public record UpdateRatingRequest(double Rating);
