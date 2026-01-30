using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_Tb_CustomerPackingTag_GroupPrint : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints");

            migrationBuilder.AlterColumn<string>(
                name: "UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<long>(
                name: "RunningNumberForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "GroupPrintId",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "UniqueForCustomer",
                unique: true,
                filter: "[UniqueForCustomer] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints");

            migrationBuilder.AlterColumn<string>(
                name: "UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RunningNumberForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<string>(
                name: "GroupPrintId",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "UniqueForCustomer",
                unique: true);
        }
    }
}
