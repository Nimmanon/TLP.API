using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_PC_BalanceMat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PC_BalanceMat_Headers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastChangeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DumpForecast = table.Column<int>(type: "int", nullable: false),
                    DumpSupply = table.Column<int>(type: "int", nullable: false),
                    DumpPurchaseMonitor = table.Column<int>(type: "int", nullable: false),
                    DumpStockOnhand = table.Column<int>(type: "int", nullable: false),
                    DumpQuantityConversions = table.Column<int>(type: "int", nullable: false),
                    BalanceForecast = table.Column<bool>(type: "bit", nullable: false),
                    BalancePurchaseDelivery = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_BalanceMat_Headers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PC_BalanceMat_Confirms",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PC_BalanceMat_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodWeek = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderItemId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UnitId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ConfirmQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_BalanceMat_Confirms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PC_BalanceMat_Confirms_PC_BalanceMat_Headers_PC_BalanceMat_HeaderId",
                        column: x => x.PC_BalanceMat_HeaderId,
                        principalTable: "PC_BalanceMat_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PC_BalanceMat_Forecasts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PC_BalanceMat_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    ProductId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PlanDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodWeek = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    UnitId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    UnConfirmQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_BalanceMat_Forecasts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PC_BalanceMat_Forecasts_PC_BalanceMat_Headers_PC_BalanceMat_HeaderId",
                        column: x => x.PC_BalanceMat_HeaderId,
                        principalTable: "PC_BalanceMat_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PC_BalanceMat_PurchaseMonitors",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PC_BalanceMat_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    SupplierId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderCreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodWeek = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderItemId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UnitId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    NetPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    OrderedQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    DeliveredQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    RemainQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_BalanceMat_PurchaseMonitors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PC_BalanceMat_PurchaseMonitors_PC_BalanceMat_Headers_PC_BalanceMat_HeaderId",
                        column: x => x.PC_BalanceMat_HeaderId,
                        principalTable: "PC_BalanceMat_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PC_BalanceMat_QuantityConversions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PC_BalanceMat_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    ProductId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuantityQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    QuantityUnitId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CorrespondingQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CorrespondingUnitId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_BalanceMat_QuantityConversions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PC_BalanceMat_QuantityConversions_PC_BalanceMat_Headers_PC_BalanceMat_HeaderId",
                        column: x => x.PC_BalanceMat_HeaderId,
                        principalTable: "PC_BalanceMat_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PC_BalanceMat_StockOnhands",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PC_BalanceMat_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    ProductId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    StorageLocation = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    UnitId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    OnhandQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_BalanceMat_StockOnhands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PC_BalanceMat_StockOnhands_PC_BalanceMat_Headers_PC_BalanceMat_HeaderId",
                        column: x => x.PC_BalanceMat_HeaderId,
                        principalTable: "PC_BalanceMat_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PC_BalanceMat_Supplys",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PC_BalanceMat_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderId = table.Column<long>(type: "bigint", nullable: false),
                    ReffKey = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ProductId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    LatestEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodWeek = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    UnitId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PlannedQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    FulfilledQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    OpenQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_BalanceMat_Supplys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PC_BalanceMat_Supplys_PC_BalanceMat_Headers_PC_BalanceMat_HeaderId",
                        column: x => x.PC_BalanceMat_HeaderId,
                        principalTable: "PC_BalanceMat_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PC_BalanceMat_Confirms_PC_BalanceMat_HeaderId_ProductId_PeriodWeek_UnitId",
                table: "PC_BalanceMat_Confirms",
                columns: new[] { "PC_BalanceMat_HeaderId", "ProductId", "PeriodWeek", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_PC_BalanceMat_Forecasts_PC_BalanceMat_HeaderId_ProductId_PeriodWeek_UnitId",
                table: "PC_BalanceMat_Forecasts",
                columns: new[] { "PC_BalanceMat_HeaderId", "ProductId", "PeriodWeek", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_PC_BalanceMat_PurchaseMonitors_PC_BalanceMat_HeaderId_ProductId_PeriodWeek_UnitId",
                table: "PC_BalanceMat_PurchaseMonitors",
                columns: new[] { "PC_BalanceMat_HeaderId", "ProductId", "PeriodWeek", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_PC_BalanceMat_PurchaseMonitors_PC_BalanceMat_HeaderId_PurchaseOrderId_PurchaseOrderItemId",
                table: "PC_BalanceMat_PurchaseMonitors",
                columns: new[] { "PC_BalanceMat_HeaderId", "PurchaseOrderId", "PurchaseOrderItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PC_BalanceMat_QuantityConversions_PC_BalanceMat_HeaderId",
                table: "PC_BalanceMat_QuantityConversions",
                column: "PC_BalanceMat_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PC_BalanceMat_StockOnhands_PC_BalanceMat_HeaderId_ProductId_UnitId",
                table: "PC_BalanceMat_StockOnhands",
                columns: new[] { "PC_BalanceMat_HeaderId", "ProductId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_PC_BalanceMat_Supplys_PC_BalanceMat_HeaderId_ProductId_PeriodWeek_UnitId",
                table: "PC_BalanceMat_Supplys",
                columns: new[] { "PC_BalanceMat_HeaderId", "ProductId", "PeriodWeek", "UnitId" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PC_BalanceMat_Confirms");

            migrationBuilder.DropTable(
                name: "PC_BalanceMat_Forecasts");

            migrationBuilder.DropTable(
                name: "PC_BalanceMat_PurchaseMonitors");

            migrationBuilder.DropTable(
                name: "PC_BalanceMat_QuantityConversions");

            migrationBuilder.DropTable(
                name: "PC_BalanceMat_StockOnhands");

            migrationBuilder.DropTable(
                name: "PC_BalanceMat_Supplys");

            migrationBuilder.DropTable(
                name: "PC_BalanceMat_Headers");
        }
    }
}
