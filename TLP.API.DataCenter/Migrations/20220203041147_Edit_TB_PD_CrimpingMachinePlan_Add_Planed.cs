using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_PD_CrimpingMachinePlan_Add_Planed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Planed",
                table: "PD_CrimpingMachinePlans",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

        
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Planed",
                table: "PD_CrimpingMachinePlans");


        }
    }
}
