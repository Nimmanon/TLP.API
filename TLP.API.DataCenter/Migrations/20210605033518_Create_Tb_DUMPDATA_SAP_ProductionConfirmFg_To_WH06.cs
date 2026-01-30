using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Tb_DUMPDATA_SAP_ProductionConfirmFg_To_WH06 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_ProductionConfirmFg_To_WH06s",
                columns: table => new
                {
                    ConfID = table.Column<long>(type: "bigint", nullable: false),
                    ConfTypeID = table.Column<int>(type: "int", nullable: false),
                    ConfTypeText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ReversalStatusID = table.Column<int>(type: "int", nullable: false),
                    ReversalStatusText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ReversedConfirmationID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ActualExecutionOnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SapProductionOrder = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AxOrderNo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    TaskID = table.Column<long>(type: "bigint", nullable: false),
                    ProductID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductCategoryID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductCategoryText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    LogisticsAreaID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    IdentifiedStockID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ConfirmedScrapQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ConfirmedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IncreasingQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DecreasingQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EffectiveQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RouteCardID = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_ProductionConfirmFg_To_WH06s", x => x.ConfID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_ProductionConfirmFg_To_WH06s");
        }
    }
}
