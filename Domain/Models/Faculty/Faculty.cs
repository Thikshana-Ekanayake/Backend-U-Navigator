namespace u_navigator_backend.Domain.Models.Faculty;

public class Faculty
{
    public int Id { get; set; }
    public int UniversityId { get; set; }         
    public string Name { get; set; }              
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public virtual University.University University { get; set; }
    public virtual ICollection<Degree.Degree> Degrees { get; set; } = new List<Degree.Degree>();
}