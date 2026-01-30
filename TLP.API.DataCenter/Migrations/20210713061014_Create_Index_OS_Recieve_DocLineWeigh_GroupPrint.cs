using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Index_OS_Recieve_DocLineWeigh_GroupPrint : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IssueBy",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "IssueDate",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReceiveBy",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceiveDate",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Zone",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLineWeigh_GroupPrints_IssueDate",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                column: "IssueDate");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLineWeigh_GroupPrints_ReceiveDate",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                column: "ReceiveDate");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLineWeigh_GroupPrints_Zone_Location",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                columns: new[] { "Zone", "Location" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OS_Recieve_DocLineWeigh_GroupPrints_IssueDate",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropIndex(
                name: "IX_OS_Recieve_DocLineWeigh_GroupPrints_ReceiveDate",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropIndex(
                name: "IX_OS_Recieve_DocLineWeigh_GroupPrints_Zone_Location",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropColumn(
                name: "IssueBy",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropColumn(
                name: "IssueDate",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropColumn(
                name: "ReceiveBy",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropColumn(
                name: "ReceiveDate",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropColumn(
                name: "Zone",
                table: "OS_Recieve_DocLineWeigh_GroupPrints");
        }
    }
}
