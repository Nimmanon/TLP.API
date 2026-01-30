using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Tb_DUMPDATA_SAP_CostEstimates_Add_VALUQTY : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ValueQty",
                table: "DUMPDATA_SAP_CostEstimates",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ValueQty",
                table: "DUMPDATA_SAP_CostEstimates");
        }
    }
}
