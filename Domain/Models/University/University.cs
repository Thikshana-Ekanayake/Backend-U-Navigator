using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace u_navigator_backend.Domain.Models.University;

public class University
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }
    public string Address { get; set; }
    public string ContactEmail { get; set; }
    public string ContactPhone { get; set; }
    public string Website { get; set; }
    public string LogoUrl { get; set; }
    public string ImageUrl { get; set; }
    public string LocationUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}