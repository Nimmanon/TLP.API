using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_PD_CrimpingMachinePlan_Add_OperationID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OperationID",
                table: "PD_CrimpingMachinePlans",
                type: "nvarchar(max)",
                nullable: true);         
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OperationID",
                table: "PD_CrimpingMachinePlans");
        }
    }
}
