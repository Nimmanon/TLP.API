using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class AC_PhysicalInventory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AC_PhysicalInventory_Periods",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuditGroupGUID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PeriodYear = table.Column<int>(type: "int", nullable: false),
                    PeriodMonth = table.Column<int>(type: "int", nullable: false),
                    AuditGroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ImportDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AC_PhysicalInventory_Periods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AC_PhysicalInventory_TaskDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AC_PhysicalInventory_PeriodId = table.Column<long>(type: "bigint", nullable: false),
                    TaskID = table.Column<long>(type: "bigint", nullable: false),
                    ResponsibleEmployeeID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    LogisticsAreaID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProductCategoryID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    StdPacking = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    ProductID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ProductDescription = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ZeroQuantityIndicator = table.Column<bool>(type: "bit", nullable: false),
                    CountedQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    UnitCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    LogisticsUnitID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    LogisticsUnitQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    IdentifiedStockID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    RestrictedQuantityIndicator = table.Column<bool>(type: "bit", nullable: false),
                    InspectionQuantityIndicator = table.Column<bool>(type: "bit", nullable: false),
                    SerialID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    SerialNumberDeleteIndicator = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AC_PhysicalInventory_TaskDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AC_PhysicalInventory_TaskDetails_AC_PhysicalInventory_Periods_AC_PhysicalInventory_PeriodId",
                        column: x => x.AC_PhysicalInventory_PeriodId,
                        principalTable: "AC_PhysicalInventory_Periods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AC_PhysicalInventory_Counters",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AC_PhysicalInventory_TaskDetailId = table.Column<long>(type: "bigint", nullable: false),
                    CalculatorFuntion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Packing = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    CountedQuantity = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    CountedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AC_PhysicalInventory_Counters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AC_PhysicalInventory_Counters_AC_PhysicalInventory_TaskDetails_AC_PhysicalInventory_TaskDetailId",
                        column: x => x.AC_PhysicalInventory_TaskDetailId,
                        principalTable: "AC_PhysicalInventory_TaskDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AC_PhysicalInventory_Counters_AC_PhysicalInventory_TaskDetailId",
                table: "AC_PhysicalInventory_Counters",
                column: "AC_PhysicalInventory_TaskDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_AC_PhysicalInventory_Periods_AuditGroupGUID",
                table: "AC_PhysicalInventory_Periods",
                column: "AuditGroupGUID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AC_PhysicalInventory_TaskDetails_AC_PhysicalInventory_PeriodId",
                table: "AC_PhysicalInventory_TaskDetails",
                column: "AC_PhysicalInventory_PeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_AC_PhysicalInventory_TaskDetails_TaskID_ItemID",
                table: "AC_PhysicalInventory_TaskDetails",
                columns: new[] { "TaskID", "ItemID" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AC_PhysicalInventory_Counters");

            migrationBuilder.DropTable(
                name: "AC_PhysicalInventory_TaskDetails");

            migrationBuilder.DropTable(
                name: "AC_PhysicalInventory_Periods");
        }
    }
}
