using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class DiseasesController : ControllerBase
{
    private readonly AppDbContext _db;
    public DiseasesController(AppDbContext db) => _db = db;

    // GET /api/diseases
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Diseases
            .Select(x => new { x.Id, x.Title })
            .ToListAsync());
}
