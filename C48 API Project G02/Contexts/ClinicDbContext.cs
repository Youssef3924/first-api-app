using C48_API_Project_G02.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace C48_API_Project_G02.Contexts
{
    public class ClinicDbContext:DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options):base(options)
                {
                    
                }
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
