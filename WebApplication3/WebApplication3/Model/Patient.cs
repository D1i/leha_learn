namespace ClinicDemo.Models;

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public DateTime BirthDate { get; set; }

    public List<PatientDisease> PatientDiseases { get; set; } = new();
}
