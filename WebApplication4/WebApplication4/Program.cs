using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

var builder = WebApplication.CreateBuilder(args);

// БД
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// MVC-контроллеры + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// применяем миграции и первичное заполнение (seed)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Doctors.Any())
    {
        var doc1 = new Doctor { Name = "Ирина Соколова", Specialization = "Терапевт" };
        var doc2 = new Doctor { Name = "Андрей Ким", Specialization = "Кардиолог" };
        var flu = new Disease { Title = "Грипп" };
        var htn = new Disease { Title = "Гипертония" };

        var p1 = new Patient { Name = "Павел Иванов", Doctor = doc1, Diseases = new() { flu } };
        var p2 = new Patient { Name = "Мария Петрова", Doctor = doc2, Diseases = new() { htn } };

        db.AddRange(doc1, doc2, flu, htn, p1, p2);
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();

public class AppDbContext : DbContext
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Disease> Diseases => Set<Disease>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasOne(p => p.Doctor)
            .WithMany(d => d.Patients)
            .HasForeignKey(p => p.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Patient>()
            .HasMany(p => p.Diseases)
            .WithMany(d => d.Patients)
            .UsingEntity(j => j.ToTable("PatientDiseases"));
    }
}

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
    public List<Disease> Diseases { get; set; } = new();
}

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Specialization { get; set; } = "";
    public List<Patient> Patients { get; set; } = new();
}

public class Disease
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public List<Patient> Patients { get; set; } = new();
}
