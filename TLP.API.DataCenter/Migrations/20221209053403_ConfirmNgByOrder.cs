using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class ConfirmNgByOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateTable(
                name: "PD_ConfirmNgByOrderHeader",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgStatrDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Section = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    CalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MoveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MoveConfirmationID = table.Column<long>(type: "bigint", nullable: true),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_ConfirmNgByOrderHeader", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PD_ConfirmNgByOrderDetail",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PD_ConfirmNgByOrderHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    ReffShopFloorID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionTaskID = table.Column<long>(type: "bigint", nullable: false),
                    OperationID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ActivityID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LineItemGroupID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ScarpQty = table.Column<decimal>(type: "decimal(16,4)", precision: 16, scale: 4, nullable: false),
                    ProcessedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompleteStep_1 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_2 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_3 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_4 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_5 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_6 = table.Column<bool>(type: "bit", nullable: false),
                    ErrorStep = table.Column<bool>(type: "bit", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_ConfirmNgByOrderDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PD_ConfirmNgByOrderDetail_PD_ConfirmNgByOrderHeader_PD_ConfirmNgByOrderHeaderId",
                        column: x => x.PD_ConfirmNgByOrderHeaderId,
                        principalTable: "PD_ConfirmNgByOrderHeader",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PD_ConfirmNgByOrderReserveLot",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PD_ConfirmNgByOrderDetailId = table.Column<long>(type: "bigint", nullable: false),
                    IdentifiedStockID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceLogisticsAreaID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReserveQty = table.Column<decimal>(type: "decimal(16,4)", precision: 16, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_ConfirmNgByOrderReserveLot", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PD_ConfirmNgByOrderReserveLot_PD_ConfirmNgByOrderDetail_PD_ConfirmNgByOrderDetailId",
                        column: x => x.PD_ConfirmNgByOrderDetailId,
                        principalTable: "PD_ConfirmNgByOrderDetail",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PD_ConfirmNgByOrderDetail_PD_ConfirmNgByOrderHeaderId",
                table: "PD_ConfirmNgByOrderDetail",
                column: "PD_ConfirmNgByOrderHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PD_ConfirmNgByOrderDetail_ReffShopFloorID",
                table: "PD_ConfirmNgByOrderDetail",
                column: "ReffShopFloorID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PD_ConfirmNgByOrderHeader_DocumentName",
                table: "PD_ConfirmNgByOrderHeader",
                column: "DocumentName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PD_ConfirmNgByOrderReserveLot_PD_ConfirmNgByOrderDetailId",
                table: "PD_ConfirmNgByOrderReserveLot",
                column: "PD_ConfirmNgByOrderDetailId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PD_ConfirmNgByOrderReserveLot");

            migrationBuilder.DropTable(
                name: "PD_ConfirmNgByOrderDetail");

            migrationBuilder.DropTable(
                name: "PD_ConfirmNgByOrderHeader");
        }
    }
}
