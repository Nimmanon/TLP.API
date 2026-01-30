using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class CreateTB_PN_CustomerPackingTagMCP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PN_PackingTagMCP_Headers",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderIDMCP = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Line = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ShopName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Seq = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProductID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductDetail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LabelQty = table.Column<int>(type: "int", nullable: false),
                    StdPack = table.Column<int>(type: "int", nullable: false),
                    ProductionOrderIDTLP = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RunningNumberText = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    UserInput = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Create_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Create_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Update_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Update_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_PackingTagMCP_Headers", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PN_PackingTagMCP_RunningNumbers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    RunningNumberText = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_PackingTagMCP_RunningNumbers", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PN_PackingTagMCP_Statuses",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "0, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_PackingTagMCP_Statuses", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PN_PackingTagMCP_Details",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PN_PackingTagMCP_Headers_ID = table.Column<long>(type: "bigint", nullable: false),
                    GenerateDate = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LabelSubIndex = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Create_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Create_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Update_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Update_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_PackingTagMCP_Details", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PN_PackingTagMCP_Details_PN_PackingTagMCP_Headers_PN_PackingTagMCP_Headers_ID",
                        column: x => x.PN_PackingTagMCP_Headers_ID,
                        principalTable: "PN_PackingTagMCP_Headers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PN_PackingTagMCP_Details_PN_PackingTagMCP_Headers_ID",
                table: "PN_PackingTagMCP_Details",
                column: "PN_PackingTagMCP_Headers_ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PN_PackingTagMCP_Details");

            migrationBuilder.DropTable(
                name: "PN_PackingTagMCP_RunningNumbers");

            migrationBuilder.DropTable(
                name: "PN_PackingTagMCP_Statuses");

            migrationBuilder.DropTable(
                name: "PN_PackingTagMCP_Headers");
        }
    }
}
