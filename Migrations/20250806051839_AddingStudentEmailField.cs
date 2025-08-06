using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UnniversitySystem_EF_Core.Migrations
{
    /// <inheritdoc />
    public partial class AddingStudentEmailField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StudentEmail",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentEmail",
                table: "Students");
        }
    }
}
