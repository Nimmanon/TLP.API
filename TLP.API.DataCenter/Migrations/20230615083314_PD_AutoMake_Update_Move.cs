using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class PD_AutoMake_Update_Move : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MatType",
                table: "PD_AutoMake_Headers",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "MoveConfirmationID",
                table: "PD_AutoMake_Headers",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MoveDate",
                table: "PD_AutoMake_Headers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MoveComplete",
                table: "PD_AutoMake_Details",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MoveWait",
                table: "PD_AutoMake_Details",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MatType",
                table: "PD_AutoMake_Headers");

            migrationBuilder.DropColumn(
                name: "MoveConfirmationID",
                table: "PD_AutoMake_Headers");

            migrationBuilder.DropColumn(
                name: "MoveDate",
                table: "PD_AutoMake_Headers");

            migrationBuilder.DropColumn(
                name: "MoveComplete",
                table: "PD_AutoMake_Details");

            migrationBuilder.DropColumn(
                name: "MoveWait",
                table: "PD_AutoMake_Details");
        }
    }
}
