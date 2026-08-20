using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixStudentDepartmentForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Students\" DROP CONSTRAINT IF EXISTS \"FK_Students_Departments_DepartmentId1\";");
            migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_Students_DepartmentId1\";");
            migrationBuilder.Sql("ALTER TABLE \"Students\" DROP COLUMN IF EXISTS \"DepartmentId1\";");

            migrationBuilder.Sql("ALTER TABLE \"Students\" DROP COLUMN IF EXISTS \"CreatedBy\";");
            migrationBuilder.Sql("ALTER TABLE \"Students\" DROP COLUMN IF EXISTS \"UpdatedBy\";");
            migrationBuilder.Sql("ALTER TABLE \"Students\" DROP COLUMN IF EXISTS \"CreatedAt\";");
            migrationBuilder.Sql("ALTER TABLE \"Students\" DROP COLUMN IF EXISTS \"UpdatedAt\";");

            migrationBuilder.AlterColumn<long>(
                name: "DepartmentId",
                table: "Students",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentId",
                table: "Students",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentId",
                table: "Students",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepartmentId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_DepartmentId",
                table: "Students");

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "Students",
                type: "integer",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "CreatedBy",
                table: "Students",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "DepartmentId1",
                table: "Students",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "LastUpdatedBy",
                table: "Students",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentId1",
                table: "Students",
                column: "DepartmentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentId1",
                table: "Students",
                column: "DepartmentId1",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
