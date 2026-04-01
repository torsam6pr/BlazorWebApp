using System.Net.Http.Json;
using System.Text.Json;
using BlazorWebApp.Client.Models;

namespace BlazorWebApp.Client.Services;

public class TheaterService
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public TheaterService(HttpClient http)
    {
        _http = http;
    }

    public static async Task<List<Show>> SearchShowsAsync(string? query = null)
    {
        var url = "/api/shows";
        if (!string.IsNullOrWhiteSpace(query))
            url += $"?search={Uri.EscapeDataString(query)}";

        // try
        // {
        //     var result = await _http.GetFromJsonAsync<List<Show>>(url, _jsonOptions);
        //     return result ?? new List<Show>();
        // }
        // catch
        // {
        //     return new List<Show>();
        // }

        return [];
    }

    public async Task<Show?> GetShowAsync(string id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Show>($"/api/shows?id={id}", _jsonOptions);
        }
        catch
        {
            return null;
        }
    }

    public async Task<Show?> CreateShowAsync(Show show)
    {
        var response = await _http.PostAsJsonAsync("/api/shows", show);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<Show>(_jsonOptions);
        return null;
    }

    public async Task<List<Review>> GetReviewsAsync(string showId)
    {
        try
        {
            var result = await _http.GetFromJsonAsync<List<Review>>($"/api/reviews?showId={showId}", _jsonOptions);
            return result ?? new List<Review>();
        }
        catch
        {
            return new List<Review>();
        }
    }

    public async Task<Review?> AddReviewAsync(Review review)
    {
        var response = await _http.PostAsJsonAsync("/api/reviews", review);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<Review>(_jsonOptions);
        return null;
    }
}
