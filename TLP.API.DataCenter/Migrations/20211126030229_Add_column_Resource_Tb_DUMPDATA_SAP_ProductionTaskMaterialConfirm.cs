using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Add_column_Resource_Tb_DUMPDATA_SAP_ProductionTaskMaterialConfirm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResourceID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResourceText",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResourceID",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");

            migrationBuilder.DropColumn(
                name: "ResourceText",
                table: "DUMPDATA_SAP_ProductionTaskMaterialConfirms");
        }
    }
}
