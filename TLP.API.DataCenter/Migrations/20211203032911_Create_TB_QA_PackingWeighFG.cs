using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_QA_PackingWeighFG : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QA_PackingWeighFGs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    TaskID = table.Column<long>(type: "bigint", nullable: false),
                    Weight_PerUnit = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Weight_Gross = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Weight_Tare = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Weight_Package = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Weight_Net = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Qty_Convert = table.Column<int>(type: "int", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_PackingWeighFGs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingWeighFGs_ProductionOrderID",
                table: "QA_PackingWeighFGs",
                column: "ProductionOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingWeighFGs_ProductionOrderID_TaskID",
                table: "QA_PackingWeighFGs",
                columns: new[] { "ProductionOrderID", "TaskID" });

            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingWeighFGs_TaskID",
                table: "QA_PackingWeighFGs",
                column: "TaskID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QA_PackingWeighFGs");
        }
    }
}
