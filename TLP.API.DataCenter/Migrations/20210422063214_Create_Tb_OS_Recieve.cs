using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Tb_OS_Recieve : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OS_Recieve_DocHeaders",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShortName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    DeliveredBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ReceiveDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_DocHeaders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OS_Recieve_ProcessControl_Header",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DocType = table.Column<int>(type: "int", nullable: false),
                    DocStatus = table.Column<int>(type: "int", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ErrorMsg = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_ProcessControl_Header", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OS_Recieve_RunningNumberLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Customer = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    RunningNumberText = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_RunningNumberLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OS_Recieve_DocLines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocId = table.Column<long>(type: "bigint", nullable: false),
                    OS_Recieve_DocHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PurchaseOrderLine = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ItemDescription = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Ext_ProductionOrder = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    DeliveredQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WeighedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ConfirmQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SendToLine = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocLineType = table.Column<int>(type: "int", nullable: false),
                    DocLineStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_DocLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OS_Recieve_DocLines_OS_Recieve_DocHeaders_OS_Recieve_DocHeaderId",
                        column: x => x.OS_Recieve_DocHeaderId,
                        principalTable: "OS_Recieve_DocHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OS_Recieve_ProcessControl_Header_DocStatusChange",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OS_Recieve_ProcessControl_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    DocStatus = table.Column<int>(type: "int", nullable: false),
                    ProcessBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ProcessDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_ProcessControl_Header_DocStatusChange", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OS_Recieve_ProcessControl_Header_DocStatusChange_OS_Recieve_ProcessControl_Header_OS_Recieve_ProcessControl_HeaderId",
                        column: x => x.OS_Recieve_ProcessControl_HeaderId,
                        principalTable: "OS_Recieve_ProcessControl_Header",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OS_Recieve_DocLineWeigh_GroupPrints",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OS_Recieve_DocLineId = table.Column<long>(type: "bigint", nullable: false),
                    GroupPrintId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LotQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PackingQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PageQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PageSplit = table.Column<short>(type: "smallint", nullable: false),
                    PageMax = table.Column<short>(type: "smallint", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_DocLineWeigh_GroupPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OS_Recieve_DocLineWeigh_GroupPrints_OS_Recieve_DocLines_OS_Recieve_DocLineId",
                        column: x => x.OS_Recieve_DocLineId,
                        principalTable: "OS_Recieve_DocLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OS_Recieve_DocLineWeighs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OS_Recieve_DocLineId = table.Column<long>(type: "bigint", nullable: false),
                    UnitWeigh = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    GrossWeigh = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TareWeigh = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    NetWeigh = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WeighedBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    WeighedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_DocLineWeighs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OS_Recieve_DocLineWeighs_OS_Recieve_DocLines_OS_Recieve_DocLineId",
                        column: x => x.OS_Recieve_DocLineId,
                        principalTable: "OS_Recieve_DocLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OS_Recieve_ProcessControl_Line",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OS_Recieve_ProcessControl_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    OS_Recieve_DocLineId = table.Column<long>(type: "bigint", nullable: false),
                    Ref_NotificationId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Ref_NotificationLineId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ErrorMsg = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_ProcessControl_Line", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OS_Recieve_ProcessControl_Line_OS_Recieve_DocLines_OS_Recieve_DocLineId",
                        column: x => x.OS_Recieve_DocLineId,
                        principalTable: "OS_Recieve_DocLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OS_Recieve_ProcessControl_Line_OS_Recieve_ProcessControl_Header_OS_Recieve_ProcessControl_HeaderId",
                        column: x => x.OS_Recieve_ProcessControl_HeaderId,
                        principalTable: "OS_Recieve_ProcessControl_Header",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocHeaders_ShortName",
                table: "OS_Recieve_DocHeaders",
                column: "ShortName");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLines_DocId",
                table: "OS_Recieve_DocLines",
                column: "DocId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLines_DocLineStatus",
                table: "OS_Recieve_DocLines",
                column: "DocLineStatus");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLines_OS_Recieve_DocHeaderId",
                table: "OS_Recieve_DocLines",
                column: "OS_Recieve_DocHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLines_PurchaseOrderId_PurchaseOrderLine",
                table: "OS_Recieve_DocLines",
                columns: new[] { "PurchaseOrderId", "PurchaseOrderLine" });

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLines_Year_Month_RunningNumber",
                table: "OS_Recieve_DocLines",
                columns: new[] { "Year", "Month", "RunningNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLineWeigh_GroupPrints_GroupPrintId",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                column: "GroupPrintId");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLineWeigh_GroupPrints_OS_Recieve_DocLineId",
                table: "OS_Recieve_DocLineWeigh_GroupPrints",
                column: "OS_Recieve_DocLineId");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLineWeighs_OS_Recieve_DocLineId",
                table: "OS_Recieve_DocLineWeighs",
                column: "OS_Recieve_DocLineId");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_ProcessControl_Header_DocId",
                table: "OS_Recieve_ProcessControl_Header",
                column: "DocId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_ProcessControl_Header_DocStatusChange_OS_Recieve_ProcessControl_HeaderId",
                table: "OS_Recieve_ProcessControl_Header_DocStatusChange",
                column: "OS_Recieve_ProcessControl_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_ProcessControl_Line_OS_Recieve_DocLineId",
                table: "OS_Recieve_ProcessControl_Line",
                column: "OS_Recieve_DocLineId");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_ProcessControl_Line_OS_Recieve_ProcessControl_HeaderId",
                table: "OS_Recieve_ProcessControl_Line",
                column: "OS_Recieve_ProcessControl_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_RunningNumberLogs_Customer_Year_Month",
                table: "OS_Recieve_RunningNumberLogs",
                columns: new[] { "Customer", "Year", "Month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_RunningNumberLogs_Customer_Year_Month_RunningNumber_RunningNumberText",
                table: "OS_Recieve_RunningNumberLogs",
                columns: new[] { "Customer", "Year", "Month", "RunningNumber", "RunningNumberText" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OS_Recieve_DocLineWeigh_GroupPrints");

            migrationBuilder.DropTable(
                name: "OS_Recieve_DocLineWeighs");

            migrationBuilder.DropTable(
                name: "OS_Recieve_ProcessControl_Header_DocStatusChange");

            migrationBuilder.DropTable(
                name: "OS_Recieve_ProcessControl_Line");

            migrationBuilder.DropTable(
                name: "OS_Recieve_RunningNumberLogs");

            migrationBuilder.DropTable(
                name: "OS_Recieve_DocLines");

            migrationBuilder.DropTable(
                name: "OS_Recieve_ProcessControl_Header");

            migrationBuilder.DropTable(
                name: "OS_Recieve_DocHeaders");
        }
    }
}
