using Microsoft.EntityFrameworkCore;
using OPD_Management_Api.Models;

namespace OPD_Management_Api.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Patient>(e =>
        //    {
        //        e.ToTable("Patient_Profile");
        //        e.HasKey(p => p.PatientId);
        //        e.Property(p => p.PatientName).IsRequired().HasMaxLength(100);
        //        e.Property(p => p.Gender).HasMaxLength(10);
        //        e.Property(p => p.MobileNo).IsRequired().HasMaxLength(15);
        //        e.Property(p => p.Address).HasMaxLength(255);
        //        e.Property(p => p.Email).HasMaxLength(100);
        //        e.Property(p => p.BloodGroup).HasMaxLength(5);
        //    });

        //    modelBuilder.Entity<Doctor>(e =>
        //    {
        //        e.ToTable("Doctor_Profile");
        //        e.HasKey(d => d.DoctorId);
        //        e.Property(d => d.DoctorName).IsRequired().HasMaxLength(100);
        //        e.Property(d => d.Specialization).HasMaxLength(100);
        //        e.Property(d => d.Qualification).HasMaxLength(100);
        //        e.Property(d => d.MobileNo).HasMaxLength(15);
        //        e.Property(d => d.DoctorFee).HasPrecision(10, 2);
        //        e.Property(d => d.Status).HasConversion<string>().HasMaxLength(10);
        //    });
        //}
        public DbSet<Patient> Patients {  get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
