using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HireQuestVR.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateInterviewTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InterviewQuestions_InterviewSessions_SessionId",
                table: "InterviewQuestions");

            migrationBuilder.DropTable(
                name: "FeedbackReports");

            migrationBuilder.DropTable(
                name: "LeaderBoard");

            migrationBuilder.DropTable(
                name: "InterviewSessions");

            migrationBuilder.DropIndex(
                name: "IX_InterviewQuestions_SessionId",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "InterviewerReaction",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "QuestionDifficulty",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "QuestionOrder",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "QuestionText",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "QuestionType",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "ResponseDurationSeconds",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "ResponseScore",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "InterviewQuestions");

            migrationBuilder.RenameColumn(
                name: "AIFeedback",
                table: "InterviewQuestions",
                newName: "AiFeedback");

            migrationBuilder.RenameColumn(
                name: "UserResponseText",
                table: "InterviewQuestions",
                newName: "UserAnswer");

            migrationBuilder.RenameColumn(
                name: "UserResponseAudioURL",
                table: "InterviewQuestions",
                newName: "Feedback");

            migrationBuilder.RenameColumn(
                name: "QuestionAudioURL",
                table: "InterviewQuestions",
                newName: "Question");

            migrationBuilder.RenameColumn(
                name: "InterviewQuestionId",
                table: "InterviewQuestions",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "SessionId",
                table: "SessionProgresses",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "InterviewId",
                table: "InterviewQuestions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Score",
                table: "InterviewQuestions",
                type: "decimal(3,1)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Interviews",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GraduationYear = table.Column<int>(type: "int", nullable: false),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: false),
                    TrackName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Difficulty = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InterviewerPersonality = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    QuestionMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NumQuestions = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AverageScore = table.Column<decimal>(type: "decimal(3,1)", nullable: true),
                    UserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Interviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Interviews_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Interviews_AspNetUsers_UserId1",
                        column: x => x.UserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_InterviewId",
                table: "Sessions",
                column: "InterviewId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionProgresses_SessionId",
                table: "SessionProgresses",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewQuestions_AskedAt",
                table: "InterviewQuestions",
                column: "AskedAt");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewQuestions_InterviewId",
                table: "InterviewQuestions",
                column: "InterviewId");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_CreatedAt",
                table: "Interviews",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_Status",
                table: "Interviews",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_UserId",
                table: "Interviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_UserId1",
                table: "Interviews",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_InterviewQuestions_Interviews_InterviewId",
                table: "InterviewQuestions",
                column: "InterviewId",
                principalTable: "Interviews",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InterviewQuestions_Interviews_InterviewId",
                table: "InterviewQuestions");

            migrationBuilder.DropTable(
                name: "Interviews");

            migrationBuilder.DropIndex(
                name: "IX_Sessions_InterviewId",
                table: "Sessions");

            migrationBuilder.DropIndex(
                name: "IX_SessionProgresses_SessionId",
                table: "SessionProgresses");

            migrationBuilder.DropIndex(
                name: "IX_InterviewQuestions_AskedAt",
                table: "InterviewQuestions");

            migrationBuilder.DropIndex(
                name: "IX_InterviewQuestions_InterviewId",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "InterviewId",
                table: "InterviewQuestions");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "InterviewQuestions");

            migrationBuilder.RenameColumn(
                name: "AiFeedback",
                table: "InterviewQuestions",
                newName: "AIFeedback");

            migrationBuilder.RenameColumn(
                name: "UserAnswer",
                table: "InterviewQuestions",
                newName: "UserResponseText");

            migrationBuilder.RenameColumn(
                name: "Question",
                table: "InterviewQuestions",
                newName: "QuestionAudioURL");

            migrationBuilder.RenameColumn(
                name: "Feedback",
                table: "InterviewQuestions",
                newName: "UserResponseAudioURL");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "InterviewQuestions",
                newName: "InterviewQuestionId");

            migrationBuilder.AlterColumn<string>(
                name: "SessionId",
                table: "SessionProgresses",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "InterviewerReaction",
                table: "InterviewQuestions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuestionDifficulty",
                table: "InterviewQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QuestionOrder",
                table: "InterviewQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "QuestionText",
                table: "InterviewQuestions",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "QuestionType",
                table: "InterviewQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ResponseDurationSeconds",
                table: "InterviewQuestions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ResponseScore",
                table: "InterviewQuestions",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SessionId",
                table: "InterviewQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "InterviewSessions",
                columns: table => new
                {
                    SessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnvironmentType = table.Column<int>(type: "int", nullable: false),
                    ExperienceLevel = table.Column<int>(type: "int", nullable: false),
                    InterviewId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InterviewStatus = table.Column<int>(type: "int", nullable: false),
                    InterviewerBehavior = table.Column<int>(type: "int", nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NumberOfQuestions = table.Column<int>(type: "int", nullable: false),
                    QuestionDifficulty = table.Column<int>(type: "int", nullable: false),
                    SessionStatus = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterviewSessions", x => x.SessionId);
                    table.ForeignKey(
                        name: "FK_InterviewSessions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaderBoard",
                columns: table => new
                {
                    LeaderboardId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AverageScore = table.Column<double>(type: "float", nullable: false),
                    BestScore = table.Column<double>(type: "float", nullable: false),
                    CurrentStreak = table.Column<int>(type: "int", nullable: false),
                    GlobalRank = table.Column<int>(type: "int", nullable: false),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    LastInterviewDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LongestStreak = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    PrimaryCareer = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TotalInterviews = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaderBoard", x => x.LeaderboardId);
                    table.ForeignKey(
                        name: "FK_LeaderBoard_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeedbackReports",
                columns: table => new
                {
                    FeedbackReportId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    SessionId1 = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AverageResponseTime = table.Column<double>(type: "float", nullable: true),
                    BehavioralScore = table.Column<double>(type: "float", nullable: false),
                    CommunicationScore = table.Column<double>(type: "float", nullable: false),
                    DetailedFeedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Feedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneratedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Improvements = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsViewed = table.Column<bool>(type: "bit", nullable: false),
                    MatchLevel = table.Column<int>(type: "int", nullable: false),
                    OverallScore = table.Column<double>(type: "float", nullable: true),
                    RecommendedTopics = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Strengths = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TechnicalScore = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedbackReports", x => x.FeedbackReportId);
                    table.ForeignKey(
                        name: "FK_FeedbackReports_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeedbackReports_InterviewSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "InterviewSessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeedbackReports_InterviewSessions_SessionId1",
                        column: x => x.SessionId1,
                        principalTable: "InterviewSessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InterviewQuestions_SessionId",
                table: "InterviewQuestions",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackReports_SessionId",
                table: "FeedbackReports",
                column: "SessionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackReports_SessionId1",
                table: "FeedbackReports",
                column: "SessionId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackReports_UserId",
                table: "FeedbackReports",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewSessions_UserId",
                table: "InterviewSessions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaderBoard_UserId",
                table: "LeaderBoard",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_InterviewQuestions_InterviewSessions_SessionId",
                table: "InterviewQuestions",
                column: "SessionId",
                principalTable: "InterviewSessions",
                principalColumn: "SessionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
