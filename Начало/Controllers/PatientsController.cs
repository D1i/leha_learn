using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Начало.Data;
using Начало.Models;

namespace Начало.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PatientsController(AppDbContext db)
        {
            _db = db;
        }

        // GET api/patients
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _db.Patients.ToListAsync());
        }

        // GET api/patients/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _db.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        // POST api/patients
        [HttpPost]
        public async Task<IActionResult> Create(Patient patient)
        {
            _db.Patients.Add(patient);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }
    }
}
