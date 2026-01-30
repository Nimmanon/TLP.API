using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DumpTable_Account_And_PurchaseOrderMonitoring : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_Accounts",
                columns: table => new
                {
                    AccountId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AccountName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    LastDumpUpdate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_Accounts", x => x.AccountId);
                });

            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_PurchaseOrderMonitorings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    AccountName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderLine = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ItemDescription = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CreatePurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ext_SO = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Ext_PO = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Ext_ProductionOrder = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    OderQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeliveredQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OpenQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastDumpUpdate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_PurchaseOrderMonitorings", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_Accounts");

            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_PurchaseOrderMonitorings");
        }
    }
}
