namespace NineArchTourBuilder.Models;

public class Vehicle
{
    public int Id { get; set; }
    public string Model { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int LuggageSpace { get; set; }
    public string AcStatus { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
