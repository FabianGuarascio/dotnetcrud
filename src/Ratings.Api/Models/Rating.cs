public class Rating
{
  public int Id { get; set; }
  public int MovieId { get; set; }
  public string UserId { get; set; } = string.Empty;
  public int Score { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
