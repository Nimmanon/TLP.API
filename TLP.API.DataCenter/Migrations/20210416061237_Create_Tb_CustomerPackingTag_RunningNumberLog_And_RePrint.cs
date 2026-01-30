using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Tb_CustomerPackingTag_RunningNumberLog_And_RePrint : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PN_CustomerPackingTag_GroupPrintRepacks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    QrId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GroupPrintId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RunningNumberForCustomer = table.Column<long>(type: "bigint", nullable: true),
                    TagId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UniqueForCustomer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Customer = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    SaleOrderId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustOrder = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CustProductId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CustProductDetail = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    SapProductId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SapProductDescription = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    SapProductDetail = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductType = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CustomerSeq = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Line = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Shop = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    RequestQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PackQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PageQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PageSplit = table.Column<short>(type: "smallint", nullable: false),
                    PageMax = table.Column<short>(type: "smallint", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_CustomerPackingTag_GroupPrintRepacks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PN_CustomerPackingTag_RunningNumberLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Customer = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    RunningNumberText = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_CustomerPackingTag_RunningNumberLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrintRepacks_GroupPrintId",
                table: "PN_CustomerPackingTag_GroupPrintRepacks",
                column: "GroupPrintId");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrintRepacks_QrId",
                table: "PN_CustomerPackingTag_GroupPrintRepacks",
                column: "QrId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrintRepacks_Year_Month_RunningNumber",
                table: "PN_CustomerPackingTag_GroupPrintRepacks",
                columns: new[] { "Year", "Month", "RunningNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_RunningNumberLogs_Customer_Year_Month",
                table: "PN_CustomerPackingTag_RunningNumberLogs",
                columns: new[] { "Customer", "Year", "Month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_RunningNumberLogs_Customer_Year_Month_RunningNumber_RunningNumberText",
                table: "PN_CustomerPackingTag_RunningNumberLogs",
                columns: new[] { "Customer", "Year", "Month", "RunningNumber", "RunningNumberText" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PN_CustomerPackingTag_GroupPrintRepacks");

            migrationBuilder.DropTable(
                name: "PN_CustomerPackingTag_RunningNumberLogs");
        }
    }
}
