using Infrastructure.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[Route("api/clubs")]
[ApiController]
public class ClubsController : ControllerBase
{
    private readonly StudentManagementDBContext _dbContext;

    public ClubsController(StudentManagementDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllClubs()
    {
        var clubs = await _dbContext.Clubs
            .AsNoTracking()
            .Select(c => new { c.Id, c.Name, c.Introduction })
            .ToListAsync();

        return Ok(clubs);
    }

    [HttpGet("{clubId:long}/students")]
    public async Task<IActionResult> GetStudentsByClubId(long clubId)
    {
        var students = await _dbContext.Students
            .AsNoTracking()
            .Where(student => student.Clubs.Any(c => c.Id == clubId))
            .Select(s => $"{s.FirstName} {s.LastName}")
            .ToArrayAsync();

        return Ok(students);
    }

    [HttpGet("{clubId:long}/name")]
    public async Task<IActionResult> GetClubNameByClubId(long clubId)
    {
        var clubName = await _dbContext.Clubs
            .AsNoTracking()
            .Where(c => c.Id == clubId)
            .Select(c => c.Name)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(clubName))
        {
            return NotFound($"Club with id {clubId} was not found.");
        }

        return Ok(clubName);
    }
}
