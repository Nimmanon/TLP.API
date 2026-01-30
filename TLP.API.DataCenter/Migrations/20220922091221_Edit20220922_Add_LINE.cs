using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit20220922_Add_LINE : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AS_ProductionOrderID",
                table: "PD_ProductionRequestMatSEQs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "Line",
                table: "DUMPDATA_SAP_ProductDatas",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AS_ProductionOrderID",
                table: "PD_ProductionRequestMatSEQs");

            migrationBuilder.DropColumn(
                name: "Line",
                table: "DUMPDATA_SAP_ProductDatas");
        }
    }
}
