using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class NewTable_PN_PackingTagMCP_PlateNo_and_EditTable_PN_PackingTagMCP_Detail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Check_ByDate",
                table: "PN_PackingTagMCP_Details",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Check_ByUser",
                table: "PN_PackingTagMCP_Details",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PN_PackingTagMCP_PlateNo_ID",
                table: "PN_PackingTagMCP_Details",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "PN_PackingTagMCP_PlateNos",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlateNo = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Print = table.Column<int>(type: "int", nullable: false),
                    Start_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Start_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    End_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    End_ByDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Create_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Create_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Update_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Update_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_PackingTagMCP_PlateNos", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PN_PackingTagMCP_PlateNos");

            migrationBuilder.DropColumn(
                name: "Check_ByDate",
                table: "PN_PackingTagMCP_Details");

            migrationBuilder.DropColumn(
                name: "Check_ByUser",
                table: "PN_PackingTagMCP_Details");

            migrationBuilder.DropColumn(
                name: "PN_PackingTagMCP_PlateNo_ID",
                table: "PN_PackingTagMCP_Details");
        }
    }
}
