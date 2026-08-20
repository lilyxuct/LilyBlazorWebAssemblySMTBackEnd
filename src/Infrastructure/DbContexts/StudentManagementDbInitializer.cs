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
            await AlignDepartmentIdSequenceAsync(dbContext, cancellationToken);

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

            dbContext.Students.AddRange(
                new Student
                {
                    FirstName = "Ava",
                    LastName = "Johnson",
                    Email = new Email("ava.johnson@example.com"),
                    BirthDate = new DateOnly(2001, 2, 14),
                    GitHubUsername = "ava-johnson",
                    DepartmentId = (int)departments[0].Id
                },
                new Student
                {
                    FirstName = "Liam",
                    LastName = "Nguyen",
                    Email = new Email("liam.nguyen@example.com"),
                    BirthDate = new DateOnly(2000, 11, 4),
                    GitHubUsername = "liam-nguyen",
                    DepartmentId = (int)departments[1].Id
                },
                new Student
                {
                    FirstName = "Emma",
                    LastName = "Martinez",
                    Email = new Email("emma.martinez@example.com"),
                    BirthDate = new DateOnly(2001, 6, 23),
                    GitHubUsername = "emma-martinez",
                    DepartmentId = (int)departments[2].Id
                },
                new Student
                {
                    FirstName = "Noah",
                    LastName = "Williams",
                    Email = new Email("noah.williams@example.com"),
                    BirthDate = new DateOnly(1999, 9, 12),
                    GitHubUsername = "noah-williams",
                    DepartmentId = (int)departments[3].Id
                },
                new Student
                {
                    FirstName = "Olivia",
                    LastName = "Brown",
                    Email = new Email("olivia.brown@example.com"),
                    BirthDate = new DateOnly(2002, 1, 8),
                    GitHubUsername = "olivia-brown",
                    DepartmentId = (int)departments[4].Id
                },
                new Student
                {
                    FirstName = "Ethan",
                    LastName = "Davis",
                    Email = new Email("ethan.davis@example.com"),
                    BirthDate = new DateOnly(2000, 4, 2),
                    GitHubUsername = "ethan-davis",
                    DepartmentId = (int)departments[5].Id
                },
                new Student
                {
                    FirstName = "Sophia",
                    LastName = "Wilson",
                    Email = new Email("sophia.wilson@example.com"),
                    BirthDate = new DateOnly(2001, 10, 30),
                    GitHubUsername = "sophia-wilson",
                    DepartmentId = (int)departments[6].Id
                },
                new Student
                {
                    FirstName = "Mason",
                    LastName = "Anderson",
                    Email = new Email("mason.anderson@example.com"),
                    BirthDate = new DateOnly(1998, 12, 15),
                    GitHubUsername = "mason-anderson",
                    DepartmentId = (int)departments[7].Id
                },
                new Student
                {
                    FirstName = "Isabella",
                    LastName = "Thomas",
                    Email = new Email("isabella.thomas@example.com"),
                    BirthDate = new DateOnly(2002, 3, 19),
                    GitHubUsername = "isabella-thomas",
                    DepartmentId = (int)departments[8].Id
                },
                new Student
                {
                    FirstName = "Lucas",
                    LastName = "Taylor",
                    Email = new Email("lucas.taylor@example.com"),
                    BirthDate = new DateOnly(2001, 7, 6),
                    GitHubUsername = "lucas-taylor",
                    DepartmentId = (int)departments[9].Id
                },
                new Student
                {
                    FirstName = "Mia",
                    LastName = "Moore",
                    Email = new Email("mia.moore@example.com"),
                    BirthDate = new DateOnly(2000, 5, 28),
                    GitHubUsername = "mia-moore",
                    DepartmentId = (int)departments[10].Id
                },
                new Student
                {
                    FirstName = "James",
                    LastName = "Jackson",
                    Email = new Email("james.jackson@example.com"),
                    BirthDate = new DateOnly(1999, 8, 11),
                    GitHubUsername = "james-jackson",
                    DepartmentId = (int)departments[11].Id
                },
                new Student
                {
                    FirstName = "Charlotte",
                    LastName = "White",
                    Email = new Email("charlotte.white@example.com"),
                    BirthDate = new DateOnly(2002, 2, 5),
                    GitHubUsername = "charlotte-white",
                    DepartmentId = (int)departments[12].Id
                },
                new Student
                {
                    FirstName = "Benjamin",
                    LastName = "Harris",
                    Email = new Email("benjamin.harris@example.com"),
                    BirthDate = new DateOnly(2001, 1, 26),
                    GitHubUsername = "benjamin-harris",
                    DepartmentId = (int)departments[13].Id
                },
                new Student
                {
                    FirstName = "Amelia",
                    LastName = "Martin",
                    Email = new Email("amelia.martin@example.com"),
                    BirthDate = new DateOnly(2000, 6, 17),
                    GitHubUsername = "amelia-martin",
                    DepartmentId = (int)departments[14].Id
                },
                new Student
                {
                    FirstName = "Henry",
                    LastName = "Thompson",
                    Email = new Email("henry.thompson@example.com"),
                    BirthDate = new DateOnly(1998, 11, 9),
                    GitHubUsername = "henry-thompson",
                    DepartmentId = (int)departments[15].Id
                });

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.Clubs.AnyAsync(cancellationToken))
        {
            var students = await dbContext.Students
                .OrderBy(s => s.Id)
                .ToListAsync(cancellationToken);

            if (students.Count == 0)
            {
                return;
            }

            var clubsToSeed = new[]
            {
                new { Name = "AI Builders Club", Introduction = "Build practical AI projects and prototypes" },
                new { Name = "Cloud Computing Club", Introduction = "Learn cloud architecture and deployment practices" },
                new { Name = "Data Science Club", Introduction = "Explore data analysis, ML, and visualization" },
                new { Name = "Cyber Security Club", Introduction = "Practice secure coding and threat modeling" },
                new { Name = "Robotics Club", Introduction = "Design and program robotics systems" },
                new { Name = "Mobile Dev Club", Introduction = "Create mobile apps for Android and iOS" },
                new { Name = "Game Development Club", Introduction = "Build 2D and 3D games together" },
                new { Name = "Open Source Club", Introduction = "Contribute to open-source software projects" }
            };

            var clubEntities = clubsToSeed
                .Select((club, index) => new Club
                {
                    Name = club.Name,
                    Introduction = club.Introduction
                })
                .ToList();

            dbContext.Clubs.AddRange(clubEntities);
            await dbContext.SaveChangesAsync(cancellationToken);

            var clubs = await dbContext.Clubs
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync(cancellationToken);

            var studentsToUpdate = students.ToList();

            for (var index = 0; index < studentsToUpdate.Count; index++)
            {
                studentsToUpdate[index].Clubs.Any(c => c.Id == index);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task AlignDepartmentIdSequenceAsync(StudentManagementDBContext dbContext, CancellationToken cancellationToken)
    {
        if (!string.Equals(dbContext.Database.ProviderName, "Npgsql.EntityFrameworkCore.PostgreSQL", StringComparison.Ordinal))
        {
            return;
        }

        await dbContext.Database.ExecuteSqlRawAsync(
            """
            SELECT setval(
                pg_get_serial_sequence('"Departments"', 'Id'),
                COALESCE((SELECT MAX("Id") FROM "Departments"), 0) + 1,
                false);
            """,
            cancellationToken);
    }
}
