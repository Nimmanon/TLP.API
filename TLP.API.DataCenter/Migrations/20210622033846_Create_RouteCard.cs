using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_RouteCard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PN_RouteCard_Headers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RouteCardID = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Production_LineAssembly = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DocStatus = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_RouteCard_Headers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PN_RouteCard_RunningNumberLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    RunningNumberText = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_RouteCard_RunningNumberLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PN_RouteCard_ConfirmationDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PN_RouteCard_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    ConfID = table.Column<long>(type: "bigint", nullable: false),
                    Cancel = table.Column<bool>(type: "bit", nullable: false),
                    PostedErrorMessage = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CancelBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CancelDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_RouteCard_ConfirmationDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PN_RouteCard_ConfirmationDetails_PN_RouteCard_Headers_PN_RouteCard_HeaderId",
                        column: x => x.PN_RouteCard_HeaderId,
                        principalTable: "PN_RouteCard_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PN_RouteCard_ConfirmationDetails_PN_RouteCard_HeaderId",
                table: "PN_RouteCard_ConfirmationDetails",
                column: "PN_RouteCard_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PN_RouteCard_Headers_RouteCardID",
                table: "PN_RouteCard_Headers",
                column: "RouteCardID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_RouteCard_RunningNumberLogs_Year_Month",
                table: "PN_RouteCard_RunningNumberLogs",
                columns: new[] { "Year", "Month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_RouteCard_RunningNumberLogs_Year_Month_RunningNumber_RunningNumberText",
                table: "PN_RouteCard_RunningNumberLogs",
                columns: new[] { "Year", "Month", "RunningNumber", "RunningNumberText" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PN_RouteCard_ConfirmationDetails");

            migrationBuilder.DropTable(
                name: "PN_RouteCard_RunningNumberLogs");

            migrationBuilder.DropTable(
                name: "PN_RouteCard_Headers");
        }
    }
}
