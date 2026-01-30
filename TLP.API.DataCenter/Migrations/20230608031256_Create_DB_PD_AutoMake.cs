using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DB_PD_AutoMake : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "QuantityUnitId",
                table: "PC_BalanceMat_QuantityConversions",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProductId",
                table: "PC_BalanceMat_QuantityConversions",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CorrespondingUnitId",
                table: "PC_BalanceMat_QuantityConversions",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "CorrespondingQuantity",
                table: "PC_BalanceMat_QuantityConversions",
                type: "decimal(14,4)",
                precision: 14,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "PD_AutoMake_Headers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DocId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_AutoMake_Headers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PD_AutoMake_Details",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PD_AutoMake_HeadeID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionTaskID = table.Column<long>(type: "bigint", nullable: false),
                    OperationID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ActivityID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LineItemGroupID = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    ProductID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(16,14)", precision: 16, scale: 14, nullable: false),
                    ProcessedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdentifiedStock = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceLogisticsAreaID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TargetLogisticsAreaID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompleteStep_1 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_2 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_3 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_4 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_5 = table.Column<bool>(type: "bit", nullable: false),
                    CompleteStep_6 = table.Column<bool>(type: "bit", nullable: false),
                    ErrorStep = table.Column<bool>(type: "bit", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastXmlText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Complete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_AutoMake_Details", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PD_AutoMake_Details_PD_AutoMake_Headers_PD_AutoMake_HeadeID",
                        column: x => x.PD_AutoMake_HeadeID,
                        principalTable: "PD_AutoMake_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PD_AutoMake_Details_PD_AutoMake_HeadeID",
                table: "PD_AutoMake_Details",
                column: "PD_AutoMake_HeadeID");

            migrationBuilder.CreateIndex(
                name: "IX_PD_AutoMake_Headers_DocId",
                table: "PD_AutoMake_Headers",
                column: "DocId",
                unique: true,
                filter: "[DocId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PD_AutoMake_Headers_DocumentName",
                table: "PD_AutoMake_Headers",
                column: "DocumentName",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PD_AutoMake_Details");

            migrationBuilder.DropTable(
                name: "PD_AutoMake_Headers");

            migrationBuilder.AlterColumn<string>(
                name: "QuantityUnitId",
                table: "PC_BalanceMat_QuantityConversions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "ProductId",
                table: "PC_BalanceMat_QuantityConversions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "CorrespondingUnitId",
                table: "PC_BalanceMat_QuantityConversions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<decimal>(
                name: "CorrespondingQuantity",
                table: "PC_BalanceMat_QuantityConversions",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(14,4)",
                oldPrecision: 14,
                oldScale: 4);
        }
    }
}
