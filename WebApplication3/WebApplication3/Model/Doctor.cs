namespace ClinicDemo.Models;

public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;

    public List<DoctorSpecialization> DoctorSpecializations { get; set; } = new();
}
