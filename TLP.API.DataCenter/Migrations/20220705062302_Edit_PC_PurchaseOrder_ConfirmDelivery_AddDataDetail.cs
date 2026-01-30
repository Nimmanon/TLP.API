using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_PC_PurchaseOrder_ConfirmDelivery_AddDataDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductID",
                table: "PC_PurchaseOrder_ConfirmDeliverys",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductName",
                table: "PC_PurchaseOrder_ConfirmDeliverys",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupplierID",
                table: "PC_PurchaseOrder_ConfirmDeliverys",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupplierName",
                table: "PC_PurchaseOrder_ConfirmDeliverys",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductID",
                table: "PC_PurchaseOrder_ConfirmDeliverys");

            migrationBuilder.DropColumn(
                name: "ProductName",
                table: "PC_PurchaseOrder_ConfirmDeliverys");

            migrationBuilder.DropColumn(
                name: "SupplierID",
                table: "PC_PurchaseOrder_ConfirmDeliverys");

            migrationBuilder.DropColumn(
                name: "SupplierName",
                table: "PC_PurchaseOrder_ConfirmDeliverys");
        }
    }
}
