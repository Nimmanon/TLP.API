using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Tb_OS_Recieve_DocLine_DocStatusChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OS_Recieve_DocLine_DocStatusChanges",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OS_Recieve_DocLineId = table.Column<long>(type: "bigint", nullable: false),
                    DocStatus = table.Column<int>(type: "int", nullable: false),
                    ChangeBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_Recieve_DocLine_DocStatusChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OS_Recieve_DocLine_DocStatusChanges_OS_Recieve_DocLines_OS_Recieve_DocLineId",
                        column: x => x.OS_Recieve_DocLineId,
                        principalTable: "OS_Recieve_DocLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OS_Recieve_DocLine_DocStatusChanges_OS_Recieve_DocLineId",
                table: "OS_Recieve_DocLine_DocStatusChanges",
                column: "OS_Recieve_DocLineId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OS_Recieve_DocLine_DocStatusChanges");
        }
    }
}
