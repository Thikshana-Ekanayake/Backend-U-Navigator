using System.ComponentModel.DataAnnotations;

namespace u_navigator_backend.Application.DTOs.Student;

public class UpdateStudentDto
{
    [Required, MinLength(1)]
    public string StreamId { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string DistrictId { get; set; } = string.Empty;
}