using OPD_Management_Api.Models;

namespace OPD_Management_Api.DTOs
{
    public class DoctorResponseDto
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public string? Qualification { get; set; }
        public string? MobileNo { get; set; }
        public decimal DoctorFee { get; set; }
        public DoctorStatus Status { get; set; }
        public bool HasPhoto { get; set; }
    }
}
