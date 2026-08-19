using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DbContexts;

public static class StudentManagementDbInitializer
{
    public static async Task SeedAsync(StudentManagementDBContext dbContext, CancellationToken cancellationToken = default)
    {
        var departmentSeedData = new[]
        {
            new Department { Name = "Engineering", Description = "Software engineering and platform development" },
            new Department { Name = "Data", Description = "Data engineering and analytics" },
            new Department { Name = "Design", Description = "Product and UX design" },
            new Department { Name = "Marketing", Description = "Brand, campaign, and growth strategy" },
            new Department { Name = "Finance", Description = "Financial planning and operations" },
            new Department { Name = "Human Resources", Description = "People operations and talent management" },
            new Department { Name = "Operations", Description = "Business operations and process improvement" },
            new Department { Name = "Research", Description = "Applied research and innovation initiatives" }
        };

        var existingDepartmentNames = await dbContext.Departments
            .AsNoTracking()
            .Select(d => d.Name)
            .ToListAsync(cancellationToken);

        var missingDepartments = departmentSeedData
            .Where(seed => !existingDepartmentNames.Contains(seed.Name, StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (missingDepartments.Count > 0)
        {
            dbContext.Departments.AddRange(missingDepartments);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.Students.AnyAsync(cancellationToken))
        {
            var departments = await dbContext.Departments
                .AsNoTracking()
                .OrderBy(d => d.Id)
                .ToListAsync(cancellationToken);

            if (departments.Count == 0)
            {
                return;
            }

            long GetDepartmentId(int index) => departments[index % departments.Count].Id;

            dbContext.Students.AddRange(
                new Student
                {
                    FirstName = "Ava",
                    LastName = "Johnson",
                    Email = new Email("ava.johnson@example.com"),
                    BirthDate = new DateOnly(2001, 2, 14),
                    GitHubUsername = "ava-johnson",
                    DepartmentId = (int)GetDepartmentId(0)
                },
                new Student
                {
                    FirstName = "Liam",
                    LastName = "Nguyen",
                    Email = new Email("liam.nguyen@example.com"),
                    BirthDate = new DateOnly(2000, 11, 4),
                    GitHubUsername = "liam-nguyen",
                    DepartmentId = (int)GetDepartmentId(1)
                },
                new Student
                {
                    FirstName = "Emma",
                    LastName = "Martinez",
                    Email = new Email("emma.martinez@example.com"),
                    BirthDate = new DateOnly(2001, 6, 23),
                    GitHubUsername = "emma-martinez",
                    DepartmentId = (int)GetDepartmentId(2)
                },
                new Student
                {
                    FirstName = "Noah",
                    LastName = "Williams",
                    Email = new Email("noah.williams@example.com"),
                    BirthDate = new DateOnly(1999, 9, 12),
                    GitHubUsername = "noah-williams",
                    DepartmentId = (int)GetDepartmentId(3)
                },
                new Student
                {
                    FirstName = "Olivia",
                    LastName = "Brown",
                    Email = new Email("olivia.brown@example.com"),
                    BirthDate = new DateOnly(2002, 1, 8),
                    GitHubUsername = "olivia-brown",
                    DepartmentId = (int)GetDepartmentId(4)
                },
                new Student
                {
                    FirstName = "Ethan",
                    LastName = "Davis",
                    Email = new Email("ethan.davis@example.com"),
                    BirthDate = new DateOnly(2000, 4, 2),
                    GitHubUsername = "ethan-davis",
                    DepartmentId = (int)GetDepartmentId(5)
                },
                new Student
                {
                    FirstName = "Sophia",
                    LastName = "Wilson",
                    Email = new Email("sophia.wilson@example.com"),
                    BirthDate = new DateOnly(2001, 10, 30),
                    GitHubUsername = "sophia-wilson",
                    DepartmentId = (int)GetDepartmentId(6)
                },
                new Student
                {
                    FirstName = "Mason",
                    LastName = "Anderson",
                    Email = new Email("mason.anderson@example.com"),
                    BirthDate = new DateOnly(1998, 12, 15),
                    GitHubUsername = "mason-anderson",
                    DepartmentId = (int)GetDepartmentId(7)
                },
                new Student
                {
                    FirstName = "Isabella",
                    LastName = "Thomas",
                    Email = new Email("isabella.thomas@example.com"),
                    BirthDate = new DateOnly(2002, 3, 19),
                    GitHubUsername = "isabella-thomas",
                    DepartmentId = (int)GetDepartmentId(8)
                },
                new Student
                {
                    FirstName = "Lucas",
                    LastName = "Taylor",
                    Email = new Email("lucas.taylor@example.com"),
                    BirthDate = new DateOnly(2001, 7, 6),
                    GitHubUsername = "lucas-taylor",
                    DepartmentId = (int)GetDepartmentId(9)
                },
                new Student
                {
                    FirstName = "Mia",
                    LastName = "Moore",
                    Email = new Email("mia.moore@example.com"),
                    BirthDate = new DateOnly(2000, 5, 28),
                    GitHubUsername = "mia-moore",
                    DepartmentId = (int)GetDepartmentId(10)
                },
                new Student
                {
                    FirstName = "James",
                    LastName = "Jackson",
                    Email = new Email("james.jackson@example.com"),
                    BirthDate = new DateOnly(1999, 8, 11),
                    GitHubUsername = "james-jackson",
                    DepartmentId = (int)GetDepartmentId(11)
                },
                new Student
                {
                    FirstName = "Charlotte",
                    LastName = "White",
                    Email = new Email("charlotte.white@example.com"),
                    BirthDate = new DateOnly(2002, 2, 5),
                    GitHubUsername = "charlotte-white",
                    DepartmentId = (int)GetDepartmentId(12)
                },
                new Student
                {
                    FirstName = "Benjamin",
                    LastName = "Harris",
                    Email = new Email("benjamin.harris@example.com"),
                    BirthDate = new DateOnly(2001, 1, 26),
                    GitHubUsername = "benjamin-harris",
                    DepartmentId = (int)GetDepartmentId(13)
                },
                new Student
                {
                    FirstName = "Amelia",
                    LastName = "Martin",
                    Email = new Email("amelia.martin@example.com"),
                    BirthDate = new DateOnly(2000, 6, 17),
                    GitHubUsername = "amelia-martin",
                    DepartmentId = (int)GetDepartmentId(14)
                },
                new Student
                {
                    FirstName = "Henry",
                    LastName = "Thompson",
                    Email = new Email("henry.thompson@example.com"),
                    BirthDate = new DateOnly(1998, 11, 9),
                    GitHubUsername = "henry-thompson",
                    DepartmentId = (int)GetDepartmentId(15)
                });

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
