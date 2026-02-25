namespace NineArchTourBuilder.Models;

public class QuoteRequest
{
    public string ClientName { get; set; } = string.Empty;
    public string ArrivalDate { get; set; } = string.Empty;
    public string DepartureDate { get; set; } = string.Empty;
    public string TourTitle { get; set; } = string.Empty;
    public string HotelCategory { get; set; } = "5 Star";
    public string MealPlan { get; set; } = "BB";
    public int NumberOfNights { get; set; }
    public List<DayPlan> Days { get; set; } = new();
    public int SelectedVehicleId { get; set; }
    public decimal TotalCost { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public List<string> Inclusions { get; set; } = new();
    public List<string> Exclusions { get; set; } = new();
}

public class DayPlan
{
    public int DayNumber { get; set; }
    public int ItineraryTemplateId { get; set; }
    public string ItineraryDescription { get; set; } = string.Empty;
    public string Highlights { get; set; } = string.Empty;
    public string ItineraryImageUrl { get; set; } = string.Empty;
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string HotelDescription { get; set; } = string.Empty;
    public string HotelImageUrl { get; set; } = string.Empty;
    public string HotelStarRating { get; set; } = string.Empty;
    public string HotelLocation { get; set; } = string.Empty;
    public string Meals { get; set; } = "Breakfast included";
}

public class MasterDataResponse
{
    public List<Hotel> Hotels { get; set; } = new();
    public List<ItineraryTemplate> ItineraryTemplates { get; set; } = new();
    public List<Vehicle> Vehicles { get; set; } = new();
    public List<string> DefaultInclusions { get; set; } = new();
    public List<string> DefaultExclusions { get; set; } = new();
}
