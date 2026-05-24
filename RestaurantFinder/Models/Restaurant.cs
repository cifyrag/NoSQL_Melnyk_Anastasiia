using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RestaurantFinder.Models;

public class GeoLocation
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("type")]
    public string Type { get; set; } = "Point";

    [BsonElement("coordinates")]
    public double[] Coordinates { get; set; } = new double[2]; // [longitude, latitude]

    [BsonElement("description")]
    public string? Description { get; set; }
}

public class Restaurant
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("Name")]
    public string Name { get; set; } = null!;

    [BsonElement("Address")]
    public string Address { get; set; } = null!;

    [BsonElement("Cuisine")]
    public string Cuisine { get; set; } = null!;

    [BsonElement("CategoryId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CategoryId { get; set; } = null!;

    [BsonElement("Rating")]
    public double Rating { get; set; }

    [BsonElement("PriceLevel")]
    public int PriceLevel { get; set; } // 1-3 ($, $$, $$$)

    [BsonElement("Phone")]
    public string? Phone { get; set; }

    [BsonElement("Website")]
    public string? Website { get; set; }

    [BsonElement("Location")]
    public GeoLocation Location { get; set; } = new();

    [BsonElement("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("UpdatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    [BsonIgnore]
    public string? CategoryName { get; set; }

    [BsonIgnore]
    public int ReviewCount { get; set; }
}
