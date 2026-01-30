using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class CreateTB_PackingWeighTag : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QA_PackingRefCustomers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CustLine = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CustSeq = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CustShop = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_PackingRefCustomers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QA_PackingWeighTags",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QA_PackingWeighFGId = table.Column<long>(type: "bigint", nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    QrId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GroupPrintId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RunningNumberForCustomer = table.Column<long>(type: "bigint", nullable: true),
                    TagId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UniqueForCustomer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Customer = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    ProductDescription = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ProductDetail = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    LotQty = table.Column<short>(type: "smallint", nullable: false),
                    CustPO = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CustLine = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CustSeq = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CustShop = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    AdjQty = table.Column<int>(type: "int", nullable: false),
                    ConfirmAdjBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_PackingWeighTags", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingRefCustomers_ProductId",
                table: "QA_PackingRefCustomers",
                column: "ProductId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingWeighTags_GroupPrintId",
                table: "QA_PackingWeighTags",
                column: "GroupPrintId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingWeighTags_QA_PackingWeighFGId",
                table: "QA_PackingWeighTags",
                column: "QA_PackingWeighFGId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingWeighTags_QrId",
                table: "QA_PackingWeighTags",
                column: "QrId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingWeighTags_Year_Month_RunningNumber",
                table: "QA_PackingWeighTags",
                columns: new[] { "Year", "Month", "RunningNumber" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QA_PackingRefCustomers");

            migrationBuilder.DropTable(
                name: "QA_PackingWeighTags");
        }
    }
}
