namespace NineArchTourBuilder.Models;

public class ItineraryTemplate
{
    public int Id { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Highlights { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
