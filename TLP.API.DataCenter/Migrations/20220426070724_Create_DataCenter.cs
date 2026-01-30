using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DataCenter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DATACENTER_Logins",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeID = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActiveUser = table.Column<bool>(type: "bit", nullable: false),
                    ChangeActiveDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DATACENTER_Logins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DATACENTER_PageMasters",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    PageName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    PageDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MenuName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SelectPage = table.Column<bool>(type: "bit", nullable: false),
                    ActivePage = table.Column<bool>(type: "bit", nullable: false),
                    ChangeActiveDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DATACENTER_PageMasters", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DATACENTER_PageRoles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DATACENTER_LoginId = table.Column<long>(type: "bigint", nullable: false),
                    DATACENTER_PageMasterId = table.Column<string>(type: "nvarchar(25)", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActiveUser = table.Column<bool>(type: "bit", nullable: false),
                    ChangeActiveDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DATACENTER_PageRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DATACENTER_PageRoles_DATACENTER_Logins_DATACENTER_LoginId",
                        column: x => x.DATACENTER_LoginId,
                        principalTable: "DATACENTER_Logins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DATACENTER_PageRoles_DATACENTER_PageMasters_DATACENTER_PageMasterId",
                        column: x => x.DATACENTER_PageMasterId,
                        principalTable: "DATACENTER_PageMasters",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DATACENTER_Logins_Username",
                table: "DATACENTER_Logins",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DATACENTER_PageRoles_DATACENTER_LoginId_DATACENTER_PageMasterId",
                table: "DATACENTER_PageRoles",
                columns: new[] { "DATACENTER_LoginId", "DATACENTER_PageMasterId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DATACENTER_PageRoles_DATACENTER_PageMasterId",
                table: "DATACENTER_PageRoles",
                column: "DATACENTER_PageMasterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DATACENTER_PageRoles");

            migrationBuilder.DropTable(
                name: "DATACENTER_Logins");

            migrationBuilder.DropTable(
                name: "DATACENTER_PageMasters");
                    
        }
    }
}
