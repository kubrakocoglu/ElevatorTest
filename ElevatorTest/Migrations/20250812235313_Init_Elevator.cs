using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElevatorTest.Migrations
{
    /// <inheritdoc />
    public partial class Init_Elevator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnalyzeLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ElevatorId = table.Column<int>(type: "INTEGER", nullable: false),
                    FromFloor = table.Column<int>(type: "INTEGER", nullable: false),
                    TargetFloor = table.Column<int>(type: "INTEGER", nullable: false),
                    IsUp = table.Column<bool>(type: "INTEGER", nullable: false),
                    Decision = table.Column<string>(type: "TEXT", nullable: false),
                    AnalyzeTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyzeLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ElevatorLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ElevatorId = table.Column<int>(type: "INTEGER", nullable: false),
                    FromFloor = table.Column<int>(type: "INTEGER", nullable: false),
                    ToFloor = table.Column<int>(type: "INTEGER", nullable: false),
                    MoveTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElevatorLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ElevatorRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ElevatorId = table.Column<int>(type: "INTEGER", nullable: false),
                    RequestFloor = table.Column<int>(type: "INTEGER", nullable: false),
                    RequestTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsAnalyzed = table.Column<bool>(type: "INTEGER", nullable: false),
                    Direction = table.Column<int>(type: "INTEGER", nullable: false),
                    RequestType = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElevatorRequests", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyzeLog");

            migrationBuilder.DropTable(
                name: "ElevatorLogs");

            migrationBuilder.DropTable(
                name: "ElevatorRequests");
        }
    }
}
