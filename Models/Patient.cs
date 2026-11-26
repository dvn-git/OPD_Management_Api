namespace OPD_Management_Api.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string MobileNo { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? BloodGroup { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    }
}
