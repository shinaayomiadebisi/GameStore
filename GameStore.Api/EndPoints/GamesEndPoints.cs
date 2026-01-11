using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.EndPoints;

public static class GamesEndPoints
{
  const string GetGameEndPointName = "GetGame";

  // public static readonly List<GameSummaryDto> games = [
  //   new (
  //     1,
  //     "Street Fighter II",
  //     "Fighting",
  //     19.99M,
  //     new DateOnly(1992, 7, 15)),
  //   new (
  //     2,
  //     "Final Fantasy VII Rebirth",
  //     "RPG",
  //     69.99M,
  //     new DateOnly(2024, 2, 29)),
  //   new (
  //     3,
  //     "Astro Bot",
  //     "Platformer",
  //     59.99M,
  //     new DateOnly(2024, 9, 16)),
  // ];

  public static void MapGamesEndPoints(this WebApplication app)
  {
    var group = app.MapGroup("/games");

    // GET /games
    // group.MapGet("/", () => games);
    group.MapGet("/", async(GameStoreContext dbContext) => 
      await dbContext.Games
        .Include(game => game.Genre)
        .Select(game => new GameSummaryDto(
          game.Id,
          game.Name,
          game.Genre!.Name,
          game.Price,
          game.ReleasedDate
        ))
        .AsNoTracking()
        .ToListAsync()
    );

    // GET /games/1
    group.MapGet("/{id}", async (int id, GameStoreContext dbContext) => {
      // var game = games.Find(game => game.Id == id);
      var game = await dbContext.Games.FindAsync(id);

      // return game == null ? Results.NotFound() : Results.Ok(game);
      return game == null ? Results.NotFound() : Results.Ok(
        new GameDetailsDto(
          game.Id,
          game.Name,
          game.GenreId,
          game.Price,
          game.ReleasedDate
        )
      );
    })
    .WithName(GetGameEndPointName);

    // POST /games
    group.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) => {
      // GameDto game = new(
      //   games.Count + 1,
      //   newGame.Name,
      //   newGame.Genre,
      //   newGame.Price,
      //   newGame.ReleaseDate
      // );
      Game game = new()
      {
        Name = newGame.Name,
        GenreId = newGame.GenreId,
        Price = newGame.Price,
        ReleasedDate = newGame.ReleaseDate
      };

      // games.Add(game);
      dbContext.Games.Add(game);
      await dbContext.SaveChangesAsync();

      GameDetailsDto gameDto = new(
        game.Id,
        game.Name,
        game.GenreId,
        game.Price,
        game.ReleasedDate
      );

      return Results.CreatedAtRoute(GetGameEndPointName, new {id = gameDto.Id}, gameDto);
    });

    // PUT /games/1
    group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
    {
      // var index = games.FindIndex(game => game.Id == id);
      // if(index == -1)
      // {
      //   return Results.NotFound();
      // }
       // games[index] = new GameSummaryDto(
      //   id,
      //   updatedGame.Name,
      //   updatedGame.Genre,
      //   updatedGame.Price,
      //   updatedGame.ReleaseDate
      // );

      var existingGame = await dbContext.Games.FindAsync(id);
     
      if(existingGame is null)
      {
        return Results.NotFound();
      }

      existingGame.Name = updatedGame.Name;
      existingGame.GenreId = updatedGame.GenreId;
      existingGame.Price =updatedGame.Price;
      existingGame.ReleasedDate = updatedGame.ReleaseDate;

      await dbContext.SaveChangesAsync();

      return Results.NoContent();
    });

    // DELETE /games/1
    group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) => {
      // games.RemoveAll(game => game.Id == id);
      await dbContext.Games.Where(game => game.Id == id).ExecuteDeleteAsync();

      return Results.NoContent();
    });
  }
}
