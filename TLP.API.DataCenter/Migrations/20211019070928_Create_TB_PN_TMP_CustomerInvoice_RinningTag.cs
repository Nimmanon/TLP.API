using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_PN_TMP_CustomerInvoice_RinningTag : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PN_TMP_CustomerInvoice_RinningTags",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    InvoiceLineID = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Pack = table.Column<int>(type: "int", nullable: false),
                    TagQty = table.Column<int>(type: "int", nullable: false),
                    Page = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_TMP_CustomerInvoice_RinningTags", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PN_TMP_CustomerInvoice_RinningTags_GroupId",
                table: "PN_TMP_CustomerInvoice_RinningTags",
                column: "GroupId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PN_TMP_CustomerInvoice_RinningTags");
        }
    }
}
