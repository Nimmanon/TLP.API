using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Update_Tb_DoorScannerLock : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EXT_DoorScannerLock_Summarize",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EXT_DoorScannerLock_LocationId = table.Column<long>(type: "bigint", nullable: false),
                    EmpId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    BreakRecord = table.Column<bool>(type: "bit", nullable: false),
                    TransDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BreakIn = table.Column<bool>(type: "bit", nullable: false),
                    DateTimeIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BreakOut = table.Column<bool>(type: "bit", nullable: false),
                    DateTimeOut = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalTimeSecond = table.Column<int>(type: "int", nullable: true),
                    TotalBreakSecond = table.Column<int>(type: "int", nullable: true),
                    Error = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EXT_DoorScannerLock_Summarize", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EXT_DoorScannerLock_Summarize_EXT_DoorScannerLock_Locations_EXT_DoorScannerLock_LocationId",
                        column: x => x.EXT_DoorScannerLock_LocationId,
                        principalTable: "EXT_DoorScannerLock_Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EXT_DoorScannerLock_Summarize_EXT_DoorScannerLock_LocationId",
                table: "EXT_DoorScannerLock_Summarize",
                column: "EXT_DoorScannerLock_LocationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EXT_DoorScannerLock_Summarize");
        }
    }
}
