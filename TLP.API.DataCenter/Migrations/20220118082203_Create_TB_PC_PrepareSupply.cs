using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_PC_PrepareSupply : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PC_PrepareSupply_PrepareOrder_LineASs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderRequestedStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProductID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    PlanedQty = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    PrintDocumentProduction = table.Column<bool>(type: "bit", nullable: false),
                    PC_IssueBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PC_IssueDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PP_ReceiveBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PP_ReceiveDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PP_ReceiveToShelf = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    PP_IssueBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PP_IssueDateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_PrepareSupply_PrepareOrder_LineASs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PC_PrepareSupply_ScanTagPackingToShelfs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderRequestedStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InputProduct = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SourceAreaID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    IdentifiedStockID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PackingQty = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    ToShelf = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_PrepareSupply_ScanTagPackingToShelfs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PC_PrepareSupply_Shelfs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Responsible = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Shelf = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    UseStatus = table.Column<bool>(type: "bit", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastChangeBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    LastChangeDateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PC_PrepareSupply_Shelfs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PC_PrepareSupply_PrepareOrder_LineASs_ProductionOrderID",
                table: "PC_PrepareSupply_PrepareOrder_LineASs",
                column: "ProductionOrderID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PC_PrepareSupply_ScanTagPackingToShelfs_ProductionOrderID",
                table: "PC_PrepareSupply_ScanTagPackingToShelfs",
                column: "ProductionOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_PC_PrepareSupply_ScanTagPackingToShelfs_ProductionOrderID_InputProduct",
                table: "PC_PrepareSupply_ScanTagPackingToShelfs",
                columns: new[] { "ProductionOrderID", "InputProduct" });

            migrationBuilder.CreateIndex(
                name: "IX_PC_PrepareSupply_Shelfs_Responsible_Shelf",
                table: "PC_PrepareSupply_Shelfs",
                columns: new[] { "Responsible", "Shelf" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PC_PrepareSupply_PrepareOrder_LineASs");

            migrationBuilder.DropTable(
                name: "PC_PrepareSupply_ScanTagPackingToShelfs");

            migrationBuilder.DropTable(
                name: "PC_PrepareSupply_Shelfs");
        }
    }
}
