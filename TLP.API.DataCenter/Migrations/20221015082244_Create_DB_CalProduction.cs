using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DB_CalProduction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CAL_SeqProduction_Header",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeqPeriod = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    SeqName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EstimateDays = table.Column<int>(type: "int", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAL_SeqProduction_Header", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CAL_SeqProduction_Order",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CAL_SeqProduction_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    DueDelivery = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductionProposal = table.Column<bool>(type: "bit", nullable: false),
                    ProductionRequest = table.Column<bool>(type: "bit", nullable: false),
                    ProductionOrder = table.Column<bool>(type: "bit", nullable: false),
                    DocID = table.Column<long>(type: "bigint", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    TagLocation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrderProductType = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAL_SeqProduction_Order", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CAL_SeqProduction_Order_CAL_SeqProduction_Header_CAL_SeqProduction_HeaderId",
                        column: x => x.CAL_SeqProduction_HeaderId,
                        principalTable: "CAL_SeqProduction_Header",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CAL_SeqProduction_StockAdjust",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CAL_SeqProduction_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    MaterialID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StorageLocation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OnhandStock = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    Adj = table.Column<bool>(type: "bit", nullable: false),
                    AdjRemark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Cal = table.Column<bool>(type: "bit", nullable: false),
                    DocID = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAL_SeqProduction_StockAdjust", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CAL_SeqProduction_StockAdjust_CAL_SeqProduction_Header_CAL_SeqProduction_HeaderId",
                        column: x => x.CAL_SeqProduction_HeaderId,
                        principalTable: "CAL_SeqProduction_Header",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CAL_SeqProduction_StockOnhand",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CAL_SeqProduction_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    MaterialID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StorageLocation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OnhandStock = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    Level1 = table.Column<bool>(type: "bit", nullable: false),
                    Level2 = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAL_SeqProduction_StockOnhand", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CAL_SeqProduction_StockOnhand_CAL_SeqProduction_Header_CAL_SeqProduction_HeaderId",
                        column: x => x.CAL_SeqProduction_HeaderId,
                        principalTable: "CAL_SeqProduction_Header",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CAL_SeqProduction_SupplyOpen",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CAL_SeqProduction_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    BomRegular = table.Column<bool>(type: "bit", nullable: false),
                    BomChange = table.Column<bool>(type: "bit", nullable: false),
                    BomChangeRate = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    DocID = table.Column<long>(type: "bigint", nullable: false),
                    InputMaterialID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Open = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel1_Onhand = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel1_UsedBefore = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel1_Balance = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel1_Use = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel1_Remain = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel2_Onhand = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel2_UsedBefore = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel2_Balance = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel2_Use = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_StockLevel2_Remain = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomRegular_Case1 = table.Column<bool>(type: "bit", nullable: false),
                    BomRegular_Case2 = table.Column<bool>(type: "bit", nullable: false),
                    BomChangeInputMaterialID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BomChange_StockLevel1_Onhand = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel1_UsedBefore = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel1_Balance = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel1_Use = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel1_Remain = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel2_Onhand = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel2_UsedBefore = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel2_Balance = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel2_Use = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_StockLevel2_Remain = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    BomChange_Case1 = table.Column<bool>(type: "bit", nullable: false),
                    BomChange_Case2 = table.Column<bool>(type: "bit", nullable: false),
                    Case3 = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAL_SeqProduction_SupplyOpen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CAL_SeqProduction_SupplyOpen_CAL_SeqProduction_Header_CAL_SeqProduction_HeaderId",
                        column: x => x.CAL_SeqProduction_HeaderId,
                        principalTable: "CAL_SeqProduction_Header",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CAL_SeqProduction_Order_CAL_SeqProduction_HeaderId_DocID",
                table: "CAL_SeqProduction_Order",
                columns: new[] { "CAL_SeqProduction_HeaderId", "DocID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CAL_SeqProduction_StockAdjust_CAL_SeqProduction_HeaderId",
                table: "CAL_SeqProduction_StockAdjust",
                column: "CAL_SeqProduction_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_CAL_SeqProduction_StockAdjust_MaterialID_StorageLocation",
                table: "CAL_SeqProduction_StockAdjust",
                columns: new[] { "MaterialID", "StorageLocation" });

            migrationBuilder.CreateIndex(
                name: "IX_CAL_SeqProduction_StockOnhand_CAL_SeqProduction_HeaderId",
                table: "CAL_SeqProduction_StockOnhand",
                column: "CAL_SeqProduction_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_CAL_SeqProduction_StockOnhand_MaterialID_StorageLocation",
                table: "CAL_SeqProduction_StockOnhand",
                columns: new[] { "MaterialID", "StorageLocation" });

            migrationBuilder.CreateIndex(
                name: "IX_CAL_SeqProduction_SupplyOpen_CAL_SeqProduction_HeaderId_DocID_InputMaterialID",
                table: "CAL_SeqProduction_SupplyOpen",
                columns: new[] { "CAL_SeqProduction_HeaderId", "DocID", "InputMaterialID" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CAL_SeqProduction_Order");

            migrationBuilder.DropTable(
                name: "CAL_SeqProduction_StockAdjust");

            migrationBuilder.DropTable(
                name: "CAL_SeqProduction_StockOnhand");

            migrationBuilder.DropTable(
                name: "CAL_SeqProduction_SupplyOpen");

            migrationBuilder.DropTable(
                name: "CAL_SeqProduction_Header");
        }
    }
}
