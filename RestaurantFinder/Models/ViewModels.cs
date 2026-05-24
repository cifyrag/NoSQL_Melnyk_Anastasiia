namespace RestaurantFinder.Models;

public class RestaurantSearchViewModel
{
    public string? SearchTerm { get; set; }
    public string? CategoryId { get; set; }
    public int? MinRating { get; set; }
    public int? PriceLevel { get; set; }
    public List<Restaurant> Restaurants { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
}

public class RestaurantFormViewModel
{
    public Restaurant Restaurant { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
}

public class NearbySearchViewModel
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double RadiusKm { get; set; } = 5;
    public List<Restaurant> Restaurants { get; set; } = new();
}

public class AggregationResult
{
    public string CategoryName { get; set; } = null!;
    public int Count { get; set; }
    public double AvgRating { get; set; }
    public double AvgPrice { get; set; }
}

public class DashboardViewModel
{
    public int TotalRestaurants { get; set; }
    public int TotalReviews { get; set; }
    public int TotalCategories { get; set; }
    public List<AggregationResult> StatsByCategory { get; set; } = new();
    public List<Restaurant> TopRated { get; set; } = new();
}
