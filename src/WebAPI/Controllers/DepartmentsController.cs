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
}
