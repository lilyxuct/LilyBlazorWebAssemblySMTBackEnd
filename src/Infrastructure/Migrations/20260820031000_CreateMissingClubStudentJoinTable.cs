using Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    [DbContext(typeof(StudentManagementDBContext))]
    [Migration("20260820031000_CreateMissingClubStudentJoinTable")]
    public partial class CreateMissingClubStudentJoinTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS "ClubStudent" (
                    "ClubsId" bigint NOT NULL,
                    "StudentsId" bigint NOT NULL,
                    CONSTRAINT "PK_ClubStudent" PRIMARY KEY ("ClubsId", "StudentsId"),
                    CONSTRAINT "FK_ClubStudent_Clubs_ClubsId" FOREIGN KEY ("ClubsId") REFERENCES "Clubs" ("Id") ON DELETE CASCADE,
                    CONSTRAINT "FK_ClubStudent_Students_StudentsId" FOREIGN KEY ("StudentsId") REFERENCES "Students" ("Id") ON DELETE CASCADE
                );
                """);

            migrationBuilder.Sql(
                """
                CREATE INDEX IF NOT EXISTS "IX_ClubStudent_StudentsId"
                ON "ClubStudent" ("StudentsId");
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"ClubStudent\";");
        }
    }
}
