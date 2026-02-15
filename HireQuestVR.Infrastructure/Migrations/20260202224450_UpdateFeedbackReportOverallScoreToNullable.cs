using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HireQuestVR.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFeedbackReportOverallScoreToNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "InterviewerBehavior",
                table: "UserPreferences",
                newName: "InterviewerPersonality");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "InterviewSessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "EndedAt",
                table: "InterviewSessions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InterviewId",
                table: "InterviewSessions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InterviewStatus",
                table: "InterviewSessions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<double>(
                name: "OverallScore",
                table: "FeedbackReports",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                table: "FeedbackReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SessionId1",
                table: "FeedbackReports",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackReports_SessionId1",
                table: "FeedbackReports",
                column: "SessionId1");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackReports_InterviewSessions_SessionId1",
                table: "FeedbackReports",
                column: "SessionId1",
                principalTable: "InterviewSessions",
                principalColumn: "SessionId",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackReports_InterviewSessions_SessionId1",
                table: "FeedbackReports");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackReports_SessionId1",
                table: "FeedbackReports");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "InterviewSessions");

            migrationBuilder.DropColumn(
                name: "EndedAt",
                table: "InterviewSessions");

            migrationBuilder.DropColumn(
                name: "InterviewId",
                table: "InterviewSessions");

            migrationBuilder.DropColumn(
                name: "InterviewStatus",
                table: "InterviewSessions");

            migrationBuilder.DropColumn(
                name: "Feedback",
                table: "FeedbackReports");

            migrationBuilder.DropColumn(
                name: "SessionId1",
                table: "FeedbackReports");

            migrationBuilder.RenameColumn(
                name: "InterviewerPersonality",
                table: "UserPreferences",
                newName: "InterviewerBehavior");

            migrationBuilder.AlterColumn<double>(
                name: "OverallScore",
                table: "FeedbackReports",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
