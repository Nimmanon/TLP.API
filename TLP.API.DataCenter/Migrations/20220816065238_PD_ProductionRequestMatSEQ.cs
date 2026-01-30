using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class PD_ProductionRequestMatSEQ : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PD_ProductionRequestMatSEQs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeqName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    CaldateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstimateDays = table.Column<int>(type: "int", nullable: false),
                    SeqActive = table.Column<bool>(type: "bit", nullable: false),
                    ReasonActiveChange = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangeBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_ProductionRequestMatSEQs", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PD_ProductionRequestMatSEQs");
        }
    }
}
