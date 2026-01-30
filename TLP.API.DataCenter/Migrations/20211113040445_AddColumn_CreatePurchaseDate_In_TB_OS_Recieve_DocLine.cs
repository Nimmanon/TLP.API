using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class AddColumn_CreatePurchaseDate_In_TB_OS_Recieve_DocLine : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatePurchaseDate",
                table: "OS_Recieve_DocLines",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatePurchaseDate",
                table: "OS_Recieve_DocLines");
        }
    }
}
