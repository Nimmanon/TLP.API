using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Add_column_DUMPDATA_RecieveBefore_Month11_SAP_ProductionLogOutsourcePO : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "RecieveBefore_Month11",
                table: "DUMPDATA_SAP_ProductionLogOutsourcePOs",
                type: "decimal(16,2)",
                precision: 16,
                scale: 2,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RecieveBefore_Month11",
                table: "DUMPDATA_SAP_ProductionLogOutsourcePOs");
        }
    }
}
