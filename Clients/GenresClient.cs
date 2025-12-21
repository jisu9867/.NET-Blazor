using System;
using Blazor.Models;

namespace Blazor.Clients;

public class GenresClient(HttpClient httpClient)
{
    public async Task<Genre[]> GetGenresAsync() 
        => await httpClient.GetFromJsonAsync<Genre[]>("genres") ?? [];
}
