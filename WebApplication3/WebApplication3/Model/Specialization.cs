namespace ClinicDemo.Models;

public class Specialization
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<DoctorSpecialization> DoctorSpecializations { get; set; } = new();
}
