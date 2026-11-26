namespace OPD_Management_Api.DTOs
{
    public class PatientResponseDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public int Age { get; set; }
        public string MobileNo { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? BloodGroup { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
