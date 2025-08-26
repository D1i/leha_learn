using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PatientsController(AppDbContext db) => _db = db;

    // GET /api/patients
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Patients
            .Include(p => p.Doctor)
            .Include(p => p.Diseases)
            .ToListAsync());

    // GET /api/patients/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Patients
            .Include(p => p.Doctor)
            .Include(p => p.Diseases)
            .FirstOrDefaultAsync(p => p.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    // POST /api/patients
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Patient patient)
    {
        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }
}
