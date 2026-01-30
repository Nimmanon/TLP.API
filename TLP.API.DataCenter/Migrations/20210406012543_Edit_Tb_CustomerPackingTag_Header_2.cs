using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_Tb_CustomerPackingTag_Header_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustProductDetail",
                table: "PN_CustomerPackingTag_Headers",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SapProductDetail",
                table: "PN_CustomerPackingTag_Headers",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustProductDetail",
                table: "PN_CustomerPackingTag_Headers");

            migrationBuilder.DropColumn(
                name: "SapProductDetail",
                table: "PN_CustomerPackingTag_Headers");
        }
    }
}
