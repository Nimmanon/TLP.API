using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Tb_DUMPDATA_SAP_CostEstimates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_CostEstimates",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProducID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductCatID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductCatName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CostTypeID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CostTypeName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    MaterialID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    MaterialName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    OriginalGLID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    OriginalGLName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    MaterialCost = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: true),
                    MaterialCostCurrency = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ServiceCost = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: true),
                    ServiceCostCurrency = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    OverHeadCost = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: true),
                    OverHeadCostCurrency = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    TotalCost = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: true),
                    TotalCostCurrency = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    DUMP_Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_CostEstimates", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_CostEstimates");
        }
    }
}
