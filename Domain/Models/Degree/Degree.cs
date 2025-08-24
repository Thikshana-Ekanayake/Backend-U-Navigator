using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace u_navigator_backend.Domain.Models.Degree;

public class Degree
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("faculty_id"),   BsonRepresentation(BsonType.ObjectId)]
    public string FacultyId { get; set; } = default!;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    // UNIQUE (case-insensitive)
    [BsonElement("uni_code")]
    public string UniCode { get; set; } = string.Empty;

    [BsonElement("description")]
    public string? Description { get; set; }
    
    [BsonElement("image_url")]
    public string ImageUrl { get; set; }
    
    [BsonElement("Ol_criteria_description")]
    public string OlCriteriaDescription { get; set; }
    
    [BsonElement("Al_criteria_description")]
    public string AlCriteriaDescription { get; set; }

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; }

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; }

    
}