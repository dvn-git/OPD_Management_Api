using System.ComponentModel.DataAnnotations;

namespace OPD_Management_Api.DTOs
{
    public class PatientCreateDto
    {
        [Required, StringLength(100)]
        public string PatientName { get; set; } = string.Empty;

        [Required, StringLength(15)]
        public string MobileNo { get; set; } = string.Empty;

        public string? Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }

        [StringLength(255)] 
        public string? Address { get; set; }

        [EmailAddress] 
        public string? Email { get; set; }

        [StringLength(5)] 
        public string? BloodGroup { get; set; }
    }
}
