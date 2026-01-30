using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_DUMPDATA_SAP_ProductionConfirmFg_To_WH06_AddManual : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<bool>(
                name: "AddManual",
                table: "DUMPDATA_SAP_ProductionConfirmFg_To_WH06s",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.DropColumn(
                name: "AddManual",
                table: "DUMPDATA_SAP_ProductionConfirmFg_To_WH06s");

         
        }
    }
}
