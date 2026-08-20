using Infrastructure.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[Route("api/departments")]
[ApiController]
public class DepartmentsController : ControllerBase
{
    private readonly StudentManagementDBContext _dbContext;

    public DepartmentsController(StudentManagementDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var departments = await _dbContext.Departments
            .AsNoTracking()
            .Select(d => new { d.Id, d.Name })
            .ToListAsync();

        return Ok(departments);
    }

    [HttpGet("{departmentId:int}/name")]
    public async Task<IActionResult> GetNameById(int departmentId)
    {
        var departmentName = await _dbContext.Departments
            .AsNoTracking()
            .Where(d => d.Id == departmentId)
            .Select(d => d.Name)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(departmentName))
        {
            return NotFound($"Department with id {departmentId} was not found.");
        }

        return Ok(departmentName);
    }
}
