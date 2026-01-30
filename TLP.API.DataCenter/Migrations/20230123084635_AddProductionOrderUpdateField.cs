using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class AddProductionOrderUpdateField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AS_MaterialReadyToSupply",
                table: "PD_ProductionRequestMatSEQs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "AS_Remark",
                table: "PD_ProductionRequestMatSEQs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PD_ProductionOrderUpdateFieldHeaders",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_ProductionOrderUpdateFieldHeaders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PD_ProductionOrderUpdateFieldDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PD_ProductionOrderUpdateFieldHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    WO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LatestEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Bef_ObjectID = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Bef_WO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Bef_Remark = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Bef_LatestEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Complete = table.Column<bool>(type: "bit", nullable: false),
                    ErrorStep = table.Column<bool>(type: "bit", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_ProductionOrderUpdateFieldDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PD_ProductionOrderUpdateFieldDetails_PD_ProductionOrderUpdateFieldHeaders_PD_ProductionOrderUpdateFieldHeaderId",
                        column: x => x.PD_ProductionOrderUpdateFieldHeaderId,
                        principalTable: "PD_ProductionOrderUpdateFieldHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PD_ProductionOrderUpdateFieldDetails_PD_ProductionOrderUpdateFieldHeaderId",
                table: "PD_ProductionOrderUpdateFieldDetails",
                column: "PD_ProductionOrderUpdateFieldHeaderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PD_ProductionOrderUpdateFieldDetails");

            migrationBuilder.DropTable(
                name: "PD_ProductionOrderUpdateFieldHeaders");

            migrationBuilder.DropColumn(
                name: "AS_MaterialReadyToSupply",
                table: "PD_ProductionRequestMatSEQs");

            migrationBuilder.DropColumn(
                name: "AS_Remark",
                table: "PD_ProductionRequestMatSEQs");
        }
    }
}
