using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_AC_BillingNote : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AC_BillingNote_DocHeaders",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ShortName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AccountName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    DocId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    BillDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentTerms = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReffNo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ThaiBahtText = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    TotalNetPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TotalVatPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TotalGrossPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AC_BillingNote_DocHeaders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AC_RunningNumberLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RunningKey = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    RunningNumberText = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AC_RunningNumberLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AC_BillingNote_DocLines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AC_BillingNote_DocHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    InvoiceId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NetPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    VatPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    GrossPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AC_BillingNote_DocLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AC_BillingNote_DocLines_AC_BillingNote_DocHeaders_AC_BillingNote_DocHeaderId",
                        column: x => x.AC_BillingNote_DocHeaderId,
                        principalTable: "AC_BillingNote_DocHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AC_BillingNote_Receipts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AC_BillingNote_DocHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    DocId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SelectCheque = table.Column<bool>(type: "bit", nullable: false),
                    BankCheque = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    ChequeNo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    ChequeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SelectTransfer = table.Column<bool>(type: "bit", nullable: false),
                    BankTransfer = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    SelectCash = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AC_BillingNote_Receipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AC_BillingNote_Receipts_AC_BillingNote_DocHeaders_AC_BillingNote_DocHeaderId",
                        column: x => x.AC_BillingNote_DocHeaderId,
                        principalTable: "AC_BillingNote_DocHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AC_BillingNote_DocHeaders_DocId",
                table: "AC_BillingNote_DocHeaders",
                column: "DocId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AC_BillingNote_DocLines_AC_BillingNote_DocHeaderId",
                table: "AC_BillingNote_DocLines",
                column: "AC_BillingNote_DocHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_AC_BillingNote_DocLines_InvoiceId",
                table: "AC_BillingNote_DocLines",
                column: "InvoiceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AC_BillingNote_Receipts_AC_BillingNote_DocHeaderId",
                table: "AC_BillingNote_Receipts",
                column: "AC_BillingNote_DocHeaderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AC_BillingNote_Receipts_DocId",
                table: "AC_BillingNote_Receipts",
                column: "DocId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AC_RunningNumberLogs_Year_Month_RunningNumber_RunningNumberText",
                table: "AC_RunningNumberLogs",
                columns: new[] { "Year", "Month", "RunningNumber", "RunningNumberText" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AC_BillingNote_DocLines");

            migrationBuilder.DropTable(
                name: "AC_BillingNote_Receipts");

            migrationBuilder.DropTable(
                name: "AC_RunningNumberLogs");

            migrationBuilder.DropTable(
                name: "AC_BillingNote_DocHeaders");
        }
    }
}
