using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class NewTable_PD_PackingTagMCP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PD_PackingTagMCP_Headers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<long>(type: "bigint", nullable: false),
                    Create_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Create_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Update_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Update_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_PackingTagMCP_Headers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PD_PackingTagMCP_Statuses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_PackingTagMCP_Statuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PD_PackingTagMCP_Details",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PD_PackingTagMCP_Header_Id = table.Column<long>(type: "bigint", nullable: false),
                    GroupGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pring_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Pring_ByDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Create_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Create_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Update_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Update_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_PackingTagMCP_Details", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PD_PackingTagMCP_Details_PD_PackingTagMCP_Headers_PD_PackingTagMCP_Header_Id",
                        column: x => x.PD_PackingTagMCP_Header_Id,
                        principalTable: "PD_PackingTagMCP_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PD_PackingTagMCP_Lines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PD_PackingTagMCP_Details_Id = table.Column<long>(type: "bigint", nullable: false),
                    GenerateDate = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LabelSubIndex = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RePrint = table.Column<int>(type: "int", nullable: false),
                    Create_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Create_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Update_ByUser = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Update_ByDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_PackingTagMCP_Lines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PD_PackingTagMCP_Lines_PD_PackingTagMCP_Details_PD_PackingTagMCP_Details_Id",
                        column: x => x.PD_PackingTagMCP_Details_Id,
                        principalTable: "PD_PackingTagMCP_Details",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PD_PackingTagMCP_Details_PD_PackingTagMCP_Header_Id",
                table: "PD_PackingTagMCP_Details",
                column: "PD_PackingTagMCP_Header_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PD_PackingTagMCP_Lines_PD_PackingTagMCP_Details_Id",
                table: "PD_PackingTagMCP_Lines",
                column: "PD_PackingTagMCP_Details_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PD_PackingTagMCP_Statuses_StatusCode_Type",
                table: "PD_PackingTagMCP_Statuses",
                columns: new[] { "StatusCode", "Type" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PD_PackingTagMCP_Lines");

            migrationBuilder.DropTable(
                name: "PD_PackingTagMCP_Statuses");

            migrationBuilder.DropTable(
                name: "PD_PackingTagMCP_Details");

            migrationBuilder.DropTable(
                name: "PD_PackingTagMCP_Headers");
        }
    }
}
