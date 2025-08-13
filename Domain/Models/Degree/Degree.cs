namespace u_navigator_backend.Domain.Models.Degree;

public class Degree
{
    public int Id { get; set; }
    public int FacultyId { get; set; }                 // FK -> Faculty
    public string Name { get; set; }                   // e.g. "BSc Engineering"
    public string Description { get; set; }            // short description
    public string OlCriteria { get; set; }             // O/L criteria (nullable)
    public string AlCriteria { get; set; }             // A/L criteria (nullable)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public virtual Faculty.Faculty Faculty { get; set; }
}