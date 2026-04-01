using BlazorWebApp.Client.Models;
using Microsoft.AspNetCore.Components.Web;

namespace BlazorWebApp.Components.Pages;

public partial class TheaterMainPage
{
    private List<Show> _shows = new();
    private string _searchQuery = string.Empty;
    private bool _loading = true;
    private bool _hasSearched = false;

    protected override async Task OnInitializedAsync()
    {
        await LoadShows();
    }

    private async Task LoadShows()
    {
        _loading = true;
        _shows = await Client.Services.TheaterService.SearchShowsAsync();
        _loading = false;
    }

    private async Task DoSearch()
    {
        _loading = true;
        _hasSearched = !string.IsNullOrWhiteSpace(_searchQuery);
        _shows = await Client.Services.TheaterService.SearchShowsAsync(_searchQuery);
        _loading = false;
    }

    private async Task OnSearchKeyUp(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
            await DoSearch();
    }

    private void GoToShow(string id) => Nav.NavigateTo($"/show/{id}");

    private string GetScoreClass(double score) => score switch
    {
        >= 8 => "score-great",
        >= 6 => "score-good",
        >= 4 => "score-fair",
        > 0 => "score-poor",
        _ => "score-none"
    };

    private static string TruncateText(string text, int maxLength) =>
        text.Length <= maxLength ? text : text[..maxLength] + "...";
}