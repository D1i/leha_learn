using ClinicDemo.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApplication3.Model; // тут указываешь свой namespace, где лежат Patient, Doctor и т.д.

namespace WebApplication3.Entities
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Disease> Diseases { get; set; }
        public DbSet<Specialization> Specializations { get; set; }

        // если будут связи многие-ко-многим, можно описать OnModelCreating
    }
}
