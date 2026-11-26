using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OPD_Management_Api.Models;


namespace OPD_Management_Api.Data.Configurations
{
    public class DoctorConfiguration:IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.ToTable("Doctor_Profile");
            builder.HasKey(d => d.DoctorId);
            builder.Property(d => d.DoctorName).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Specialization).HasMaxLength(100);
            builder.Property(d => d.Qualification).HasMaxLength(100);
            builder.Property(d => d.MobileNo).HasMaxLength(15);
            builder.Property(d => d.DoctorFee).HasPrecision(10, 2);
            builder.Property(d => d.Photo).HasColumnType("varbinary(max)");
            builder.Property(d => d.PhotoContentType).HasMaxLength(50);
            builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(10);
        }
    }
}
