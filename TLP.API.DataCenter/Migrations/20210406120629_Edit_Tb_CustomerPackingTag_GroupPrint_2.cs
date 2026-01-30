using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_Tb_CustomerPackingTag_GroupPrint_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_QrId",
                table: "PN_CustomerPackingTag_GroupPrints");

            migrationBuilder.DropIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints");

            migrationBuilder.DropIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_Year_Month_Customer_RunningNumberForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints");

            migrationBuilder.DropColumn(
                name: "Customer",
                table: "PN_CustomerPackingTag_GroupPrints");

            migrationBuilder.RenameColumn(
                name: "LotQty",
                table: "PN_CustomerPackingTag_GroupPrints",
                newName: "RequestQty");

            migrationBuilder.AlterColumn<string>(
                name: "QrId",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_QrId",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "QrId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_QrId",
                table: "PN_CustomerPackingTag_GroupPrints");

            migrationBuilder.RenameColumn(
                name: "RequestQty",
                table: "PN_CustomerPackingTag_GroupPrints",
                newName: "LotQty");

            migrationBuilder.AlterColumn<string>(
                name: "QrId",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "Customer",
                table: "PN_CustomerPackingTag_GroupPrints",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_QrId",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "QrId",
                unique: true,
                filter: "[QrId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "UniqueForCustomer",
                unique: true,
                filter: "[UniqueForCustomer] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_Year_Month_Customer_RunningNumberForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                columns: new[] { "Year", "Month", "Customer", "RunningNumberForCustomer" },
                unique: true);
        }
    }
}
