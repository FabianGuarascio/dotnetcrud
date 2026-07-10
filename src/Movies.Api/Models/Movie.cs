public class Movie
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public int Year { get; set; }
  public string Description { get; set; } = string.Empty;
  public string? ImageUrl { get; set; }
  public double Rating { get; set; } = 0;
}
