using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_RobotMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiNote",
                table: "RobotSessions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Score",
                table: "RobotSessions",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "RobotSessions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "RobotSessions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "RobotMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RobotSessionId = table.Column<int>(type: "int", nullable: false),
                    SenderType = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AudioPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeverityScore = table.Column<double>(type: "float", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RobotMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RobotMessages_RobotSessions_RobotSessionId",
                        column: x => x.RobotSessionId,
                        principalTable: "RobotSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RobotMessages_RobotSessionId",
                table: "RobotMessages",
                column: "RobotSessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RobotMessages");

            migrationBuilder.DropColumn(
                name: "AiNote",
                table: "RobotSessions");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "RobotSessions");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "RobotSessions");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RobotSessions");
        }
    }
}
