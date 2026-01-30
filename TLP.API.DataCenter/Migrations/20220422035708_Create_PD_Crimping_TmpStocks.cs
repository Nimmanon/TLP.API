using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_PD_Crimping_TmpStocks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
     
            migrationBuilder.AddColumn<string>(
                name: "OperationID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PD_Crimping_TmpStock_ChangeLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    Zone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_Crimping_TmpStock_ChangeLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PD_Crimping_TmpStock_Locations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Zone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    ZoneName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_Crimping_TmpStock_Locations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PD_Crimping_TmpStocks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    TaskID = table.Column<long>(type: "bigint", nullable: false),
                    OperationID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    RevieveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevieveBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_Crimping_TmpStocks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PD_Crimping_TmpStock_ChangeLogs_ProductionOrderID_ChangeDate",
                table: "PD_Crimping_TmpStock_ChangeLogs",
                columns: new[] { "ProductionOrderID", "ChangeDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PD_Crimping_TmpStocks_ProductionOrderID_TaskID",
                table: "PD_Crimping_TmpStocks",
                columns: new[] { "ProductionOrderID", "TaskID" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PD_Crimping_TmpStock_ChangeLogs");

            migrationBuilder.DropTable(
                name: "PD_Crimping_TmpStock_Locations");

            migrationBuilder.DropTable(
                name: "PD_Crimping_TmpStocks");

            migrationBuilder.DropColumn(
                name: "OperationID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");

        
        }
    }
}
