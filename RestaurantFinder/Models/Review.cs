using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RestaurantFinder.Models;

public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("RestaurantId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string RestaurantId { get; set; } = null!;

    [BsonElement("AuthorName")]
    public string AuthorName { get; set; } = null!;

    [BsonElement("Text")]
    public string Text { get; set; } = null!;

    [BsonElement("Rating")]
    public int Rating { get; set; } // 1-5

    [BsonElement("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Not stored in DB
    [BsonIgnore]
    public string? RestaurantName { get; set; }
}
