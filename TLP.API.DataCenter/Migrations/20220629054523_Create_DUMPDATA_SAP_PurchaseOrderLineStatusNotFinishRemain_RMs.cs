using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    SupplierName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PurchaseOrderID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    PurchaseOrderItem = table.Column<int>(type: "int", nullable: false),
                    PurchaseOrderCreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PurchaseOrderDueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PurchaseOrderItemLastChange = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CategoryName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    OrderPlan = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: false),
                    OrderDelivered = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: false),
                    OrderRemain = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    LastDumpUpdate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs");
        }
    }
}
