using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MultiTenantApi.Models;

public class Document
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;
}