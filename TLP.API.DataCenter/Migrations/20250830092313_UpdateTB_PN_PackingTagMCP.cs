using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class UpdateTB_PN_PackingTagMCP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveryDate",
                table: "PN_PackingTagMCP_Headers",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveryDateTrue",
                table: "PN_PackingTagMCP_Headers",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeliveryTimeID",
                table: "PN_PackingTagMCP_Headers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryTimeText",
                table: "PN_PackingTagMCP_Headers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "CheckDelivery",
                table: "PN_PackingTagMCP_Details",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "PN_PackingTagMCP_DeliveryTimes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "0, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_PackingTagMCP_DeliveryTimes", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PN_PackingTagMCP_DeliveryTimes");

            migrationBuilder.DropColumn(
                name: "DeliveryDate",
                table: "PN_PackingTagMCP_Headers");

            migrationBuilder.DropColumn(
                name: "DeliveryDateTrue",
                table: "PN_PackingTagMCP_Headers");

            migrationBuilder.DropColumn(
                name: "DeliveryTimeID",
                table: "PN_PackingTagMCP_Headers");

            migrationBuilder.DropColumn(
                name: "DeliveryTimeText",
                table: "PN_PackingTagMCP_Headers");

            migrationBuilder.DropColumn(
                name: "CheckDelivery",
                table: "PN_PackingTagMCP_Details");
        }
    }
}
