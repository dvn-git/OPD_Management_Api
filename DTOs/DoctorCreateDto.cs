using OPD_Management_Api.Models;
using System.ComponentModel.DataAnnotations;

namespace OPD_Management_Api.DTOs
{
    public class DoctorCreateDto
    {
        [Required,StringLength(100)]
        public string DoctorName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Specialization { get; set; }

        [StringLength(100)]
        public string? Qualification { get; set; }

        [StringLength(15)]
        public string MobileNo { get; set; } = string.Empty;

        [Range(0, 10000)]
        public decimal DoctorFee { get; set; }
        public DoctorStatus Status { get; set; } = DoctorStatus.Active;
    }
}
