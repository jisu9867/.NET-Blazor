using System;
using Blazor.Models;

namespace Blazor.Clients;

public class GenresClient
{
    private readonly Genre[] genres = 
    [
        new Genre { Id = 1, Name = "Adventure" },
        new Genre { Id = 2, Name = "Racing" },
        new Genre { Id = 3, Name = "Puzzle" }
    ];

    public Genre[] GetGenres() => genres;
}
