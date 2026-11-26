using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OPD_Management_Api.Models;

namespace OPD_Management_Api.Data.Configurations
{
    public class PatientConfiguration: IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patient_Profile");
            builder.HasKey(p => p.PatientId);
            builder.Property(p => p.PatientName).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Gender).HasMaxLength(10);
            builder.Property(p => p.MobileNo).IsRequired().HasMaxLength(15);
            builder.Property(p => p.Address).HasMaxLength(255);
            builder.Property(p => p.Email).HasMaxLength(100);
            builder.Property(p => p.BloodGroup).HasMaxLength(5);
        }
    }
}
