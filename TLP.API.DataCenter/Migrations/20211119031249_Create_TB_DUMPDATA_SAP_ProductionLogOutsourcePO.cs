using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_DUMPDATA_SAP_ProductionLogOutsourcePO : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_ProductionLogOutsourcePOs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    Ext_ProductionOrder = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AccountId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderLine = table.Column<int>(type: "int", nullable: false),
                    CreatePurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OderQty = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_ProductionLogOutsourcePOs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionLogOutsourcePOs_Ext_ProductionOrder",
                table: "DUMPDATA_SAP_ProductionLogOutsourcePOs",
                column: "Ext_ProductionOrder");

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionLogOutsourcePOs_ProductionOrderID",
                table: "DUMPDATA_SAP_ProductionLogOutsourcePOs",
                column: "ProductionOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_DUMPDATA_SAP_ProductionLogOutsourcePOs_PurchaseOrderId_PurchaseOrderLine",
                table: "DUMPDATA_SAP_ProductionLogOutsourcePOs",
                columns: new[] { "PurchaseOrderId", "PurchaseOrderLine" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_ProductionLogOutsourcePOs");
        }
    }
}
