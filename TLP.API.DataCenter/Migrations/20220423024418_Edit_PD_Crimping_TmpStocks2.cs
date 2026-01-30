using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_PD_Crimping_TmpStocks2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusOfOrder",
                table: "PD_Crimping_TmpStocks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "TaskID",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints",
                type: "bigint",
                nullable: true);       
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
                name: "StatusOfOrder",
                table: "PD_Crimping_TmpStocks");

            migrationBuilder.DropColumn(
                name: "TaskID",
                table: "DUMPDATA_SAP_ProductionResourceReportingPoints");
        }
    }
}
