using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_DUMPDATA_SAP_ProductDatas_Add_PackingList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CartonSize",
                table: "DUMPDATA_SAP_ProductDatas",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PackingWeight",
                table: "DUMPDATA_SAP_ProductDatas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CartonSize",
                table: "DUMPDATA_SAP_ProductDatas");

            migrationBuilder.DropColumn(
                name: "PackingWeight",
                table: "DUMPDATA_SAP_ProductDatas");
        }
    }
}
