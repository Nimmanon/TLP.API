using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_AC_PhysicalInventory2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AddData",
                table: "AC_PhysicalInventory_TaskDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "AC_PhysicalInventory_RelateLocations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AC_PhysicalInventory_PeriodId = table.Column<long>(type: "bigint", nullable: false),
                    LogisticsAreaID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    InUse = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AC_PhysicalInventory_RelateLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AC_PhysicalInventory_RelateLocations_AC_PhysicalInventory_Periods_AC_PhysicalInventory_PeriodId",
                        column: x => x.AC_PhysicalInventory_PeriodId,
                        principalTable: "AC_PhysicalInventory_Periods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_MaterialDatas",
                columns: table => new
                {
                    ProductId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductCust = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProductDetail = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductCatId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductWeight = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: false),
                    AxPartNo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    UnitCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductPacking = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_MaterialDatas", x => x.ProductId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AC_PhysicalInventory_RelateLocations_AC_PhysicalInventory_PeriodId_LogisticsAreaID",
                table: "AC_PhysicalInventory_RelateLocations",
                columns: new[] { "AC_PhysicalInventory_PeriodId", "LogisticsAreaID" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AC_PhysicalInventory_RelateLocations");

            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_MaterialDatas");

            migrationBuilder.DropColumn(
                name: "AddData",
                table: "AC_PhysicalInventory_TaskDetails");
        }
    }
}
