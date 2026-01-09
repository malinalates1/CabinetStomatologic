using CabinetStomatologic.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CabinetStomatologic.API.Data
{
    public class CabinetContext : DbContext
    {
        public CabinetContext(DbContextOptions<CabinetContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
