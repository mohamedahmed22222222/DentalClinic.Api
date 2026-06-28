
using DentalClinic.Api.Entities;
using Microsoft.EntityFrameworkCore;
namespace DentalClinic.Api.Data
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        {
            
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Treatment> Treatments { get; set; }

    }
}
