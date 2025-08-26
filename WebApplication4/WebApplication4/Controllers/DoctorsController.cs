using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly AppDbContext _db;
    public DoctorsController(AppDbContext db) => _db = db;

    // GET /api/doctors
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Doctors
            .Select(d => new { d.Id, d.Name, d.Specialization, Patients = d.Patients.Count })
            .ToListAsync());
}
