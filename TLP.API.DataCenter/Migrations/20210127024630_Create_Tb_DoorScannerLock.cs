using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Tb_DoorScannerLock : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EXT_DoorScannerLock_Locations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EXT_DoorScannerLock_Locations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EXT_DoorScannerLock_UseLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EXT_DoorScannerLock_LocationId = table.Column<long>(type: "bigint", nullable: false),
                    EmpId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    IOMD = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    UseLogDatetime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EXT_DoorScannerLock_UseLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EXT_DoorScannerLock_UseLogs_EXT_DoorScannerLock_Locations_EXT_DoorScannerLock_LocationId",
                        column: x => x.EXT_DoorScannerLock_LocationId,
                        principalTable: "EXT_DoorScannerLock_Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EXT_DoorScannerLock_UseLogs_EXT_DoorScannerLock_LocationId",
                table: "EXT_DoorScannerLock_UseLogs",
                column: "EXT_DoorScannerLock_LocationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EXT_DoorScannerLock_UseLogs");

            migrationBuilder.DropTable(
                name: "EXT_DoorScannerLock_Locations");
        }
    }
}
