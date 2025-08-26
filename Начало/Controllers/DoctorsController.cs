using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Начало.Data;
using Начало.Models;

namespace Начало.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Doctors : ControllerBase
    {
        private readonly AppDbContext _db;

        public Doctors(AppDbContext db)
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

        // PUT api/patients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Patient updatedPatient)
        {
            if (id != updatedPatient.Id) return BadRequest();

            _db.Entry(updatedPatient).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/patients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _db.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            _db.Patients.Remove(patient);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
