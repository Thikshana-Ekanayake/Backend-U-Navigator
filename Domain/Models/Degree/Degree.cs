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

    [BsonElement("Ol_criteria_min_count")]
    public int OlCriteriaMinCount { get; set; } 
    
    [BsonElement("Al_criteria_min_count")]
    public int AlCriteriaMinCount { get; set; }   

    [BsonElement("duration")]
    public string Duration { get; set; } = string.Empty;

    [BsonElement("degree_type")]
    public string DegreeType { get; set; } = string.Empty;

    //  single BSON element "stream" that stores an array of strings
    [BsonElement("stream")]
    public List<string> Stream { get; set; } = new();
    
    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; }

    [BsonElement("updated_at")]
    public DateTime UpdatedAt { get; set; }

    
}