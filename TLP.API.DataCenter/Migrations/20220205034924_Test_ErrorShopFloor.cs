using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Test_ErrorShopFloor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Get_ShopFloorError",
                columns: table => new
                {
                    UserWorkingTransactionID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionTaskID = table.Column<long>(type: "bigint", nullable: false),
                    OperationID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActivityID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserWorkingTransactionLogs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductionOrderSupplyTransID = table.Column<long>(type: "bigint", nullable: true),
                    LineItemGroupID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlannedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AllocatedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ConfirmedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PostedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IssueQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IdentifiedStockID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogisticsAreaID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReplaceProductID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReplaceOperationID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReplaceActivityID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductionOrderSupplyTransLogs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Completed = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "shopfloor_ProductionOrder_WorkingLog",
                columns: table => new
                {
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionTaskID = table.Column<long>(type: "bigint", nullable: false),
                    MainOutputProduct = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OperationID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConfirmMainResourceID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlannedQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalConfirmQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remain = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalTimeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Canceled = table.Column<int>(type: "int", nullable: true),
                    Logs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancelReason = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Get_ShopFloorError");

            migrationBuilder.DropTable(
                name: "shopfloor_ProductionOrder_WorkingLog");
        }
    }
}
