namespace BlazorWebApp.Client.Models;

public class Review
{
    public string Id { get; set; } = string.Empty;
    public string ShowId { get; set; } = string.Empty;
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}
