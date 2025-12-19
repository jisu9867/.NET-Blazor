using System;
using Blazor.Models;

namespace Blazor.Clients;

public class GamesClient
{
    private readonly List<GameSummary> games = 
    [
        new GameSummary { Id = 1, 
                          Name = "Adventure Quest", 
                          Genre = "Adventure", 
                          Price = 29.99M, 
                          ReleaseDate = new DateOnly(2022, 5, 15) },
        new GameSummary { Id = 2, 
                          Name = "Racing Pro", 
                          Genre = "Racing", 
                          Price = 49.99M, 
                          ReleaseDate = new DateOnly(2021, 11, 20) },
        new GameSummary { Id = 3, 
                          Name = "Puzzle Master", 
                          Genre = "Puzzle", 
                          Price = 19.99M, 
                          ReleaseDate = new DateOnly(2023, 2, 10) }
    ];

    private readonly Genre[] genres = new GenresClient().GetGenres();
    public GameSummary[] GetGames() => [.. games];

    public void AddGame(GameDetails newGame)
    {
        Genre genre = GetGenreById(newGame.GenreId);
        var gameSummary = new GameSummary
        {
            Id = games.Count + 1,
            Name = newGame.Name,
            Genre = genre.Name,
            Price = newGame.Price,
            ReleaseDate = newGame.ReleaseDate
        };

        games.Add(gameSummary);
    }

    

    public GameDetails GetGame(int id)
    {
        GameSummary gameSummary = GetGameSummaryById(id);
        var genre = genres.Single(genre => string.Equals(
            genre.Name,
            gameSummary.Genre,
            StringComparison.OrdinalIgnoreCase));

        return new GameDetails
        {
            Id = gameSummary.Id,
            Name = gameSummary.Name,
            GenreId = genre.Id.ToString(),
            Price = gameSummary.Price,
            ReleaseDate = gameSummary.ReleaseDate
        };
    }

    public void UpdateGame(GameDetails updatedGame)
    {
        Genre genre = GetGenreById(updatedGame.GenreId);
        GameSummary existingGame = GetGameSummaryById(updatedGame.Id);

        existingGame.Name = updatedGame.Name;
        existingGame.Genre = genre.Name;
        existingGame.Price = updatedGame.Price;
        existingGame.ReleaseDate = updatedGame.ReleaseDate;
    }

    public void DeleteGame(int id)
    {
        GameSummary gameSummary = GetGameSummaryById(id);
        games.Remove(gameSummary);
    }

    private GameSummary GetGameSummaryById(int id)
    {
        var gameSummary = games.Single(game => game.Id == id);
        ArgumentNullException.ThrowIfNull(gameSummary);
        return gameSummary;
    }

    private Genre GetGenreById(string? id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return genres.Single(genre => genre.Id == int.Parse(id));
    }

}
