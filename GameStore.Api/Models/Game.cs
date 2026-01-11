namespace GameStore.Api.Models;

public class Game
{
  public int Id { get; set; }
  
  // public string Name { get; set; } = string.Empty;
  // public string? Name { get; set; }
  public required string Name { get; set; }

  public Genre? Genre { get; set; }

  public int GenreId { get; set; }

  public decimal Price { get; set; }

  public DateOnly ReleasedDate { get; set; }
}
