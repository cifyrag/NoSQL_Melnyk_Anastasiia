using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RestaurantFinder.Models;

public class Category
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("Name")]
    public string Name { get; set; } = null!;

    [BsonElement("Description")]
    public string? Description { get; set; }
}
