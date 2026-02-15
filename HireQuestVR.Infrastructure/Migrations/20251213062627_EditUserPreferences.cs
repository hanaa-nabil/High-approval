using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HireQuestVR.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditUserPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Language",
                table: "UserPreferences");

            migrationBuilder.AddColumn<int>(
                name: "InterviewLanguage",
                table: "UserPreferences",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InterviewerGender",
                table: "UserPreferences",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InterviewLanguage",
                table: "UserPreferences");

            migrationBuilder.DropColumn(
                name: "InterviewerGender",
                table: "UserPreferences");

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "UserPreferences",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
