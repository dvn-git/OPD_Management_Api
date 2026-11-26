namespace OPD_Management_Api.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public string? Qualification { get; set; }
        public string MobileNo { get; set; } = string.Empty;
        public decimal DoctorFee { get; set; }
        public DoctorStatus Status { get; set; } = DoctorStatus.Active;
        public byte[]? Photo { get; set; }
        public string? PhotoContentType { get; set; }
    }

    public enum DoctorStatus
    {
        Active,
        Inactive
    }
}
