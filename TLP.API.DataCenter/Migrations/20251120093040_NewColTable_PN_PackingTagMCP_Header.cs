using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class NewColTable_PN_PackingTagMCP_Header : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Po",
                table: "PN_PackingTagMCP_Headers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PoItem",
                table: "PN_PackingTagMCP_Headers",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Po",
                table: "PN_PackingTagMCP_Headers");

            migrationBuilder.DropColumn(
                name: "PoItem",
                table: "PN_PackingTagMCP_Headers");
        }
    }
}
