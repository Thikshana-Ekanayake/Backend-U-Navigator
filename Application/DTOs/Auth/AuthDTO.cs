namespace u_navigator_backend.Application.DTOs.Auth
{
    public class RegisterDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // Common fields
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string ContactNumber { get; set; } = string.Empty;
        public string? NIC { get; set; } = string.Empty;



        // Role-specific fields
        // For Undergraduate
        public string University { get; set; } = string.Empty;
        public string Degree { get; set; } = string.Empty;
        public string UniversityEmail { get; set; } = string.Empty;

        // For Consultant
        public string Expertise { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }

        // For Student
        public string StreamId { get; set; } = string.Empty;
        public string DistrictId { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
