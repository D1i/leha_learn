namespace ClinicDemo.Models;

public class Disease
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<PatientDisease> PatientDiseases { get; set; } = new();
}
