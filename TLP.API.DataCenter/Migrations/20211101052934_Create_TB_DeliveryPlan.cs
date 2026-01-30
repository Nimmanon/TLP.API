using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_DeliveryPlan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PN_DeliveryPlanCals",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    REMARK = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DLVDATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PERIOD = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CREATE_USER = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_DeliveryPlanCals", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PN_DeliveryPlans",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CUST = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DLVDATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PERIOD = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    LINE = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    SEQ = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PO = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    ITEMID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    REQUEST = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    REMARK = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CREATE_USER = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    SPLIT_ID = table.Column<long>(type: "bigint", nullable: true),
                    SPLIT_STATUS = table.Column<bool>(type: "bit", nullable: false),
                    SPLIT_REMARK = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_DeliveryPlans", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PN_DeliveryPlanPairInvoices",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PN_DeliveryPlanID = table.Column<long>(type: "bigint", nullable: false),
                    INVOICEREFF = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    INVOICELINE = table.Column<int>(type: "int", nullable: true),
                    INVOICEQTY = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    CREATE_USER = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IMPORTREFF = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PN_DeliveryPlanCalID = table.Column<long>(type: "bigint", nullable: true),
                    DELETE_USER = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_DeliveryPlanPairInvoices", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PN_DeliveryPlanPairInvoices_PN_DeliveryPlans_PN_DeliveryPlanID",
                        column: x => x.PN_DeliveryPlanID,
                        principalTable: "PN_DeliveryPlans",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PN_DeliveryPlanPairTags",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PN_DeliveryPlanID = table.Column<long>(type: "bigint", nullable: false),
                    TAGID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PACKQTY = table.Column<decimal>(type: "decimal(16,2)", precision: 16, scale: 2, nullable: false),
                    SPLIT = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CREATE_USER = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PN_DeliveryPlanCalID = table.Column<long>(type: "bigint", nullable: true),
                    DELETE_USER = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_DeliveryPlanPairTags", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PN_DeliveryPlanPairTags_PN_DeliveryPlans_PN_DeliveryPlanID",
                        column: x => x.PN_DeliveryPlanID,
                        principalTable: "PN_DeliveryPlans",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PN_DeliveryPlanPairInvoices_PN_DeliveryPlanID",
                table: "PN_DeliveryPlanPairInvoices",
                column: "PN_DeliveryPlanID");

            migrationBuilder.CreateIndex(
                name: "IX_PN_DeliveryPlanPairTags_PN_DeliveryPlanID",
                table: "PN_DeliveryPlanPairTags",
                column: "PN_DeliveryPlanID");

            migrationBuilder.CreateIndex(
                name: "IX_PN_DeliveryPlans_CUST_DLVDATE",
                table: "PN_DeliveryPlans",
                columns: new[] { "CUST", "DLVDATE" });

            migrationBuilder.CreateIndex(
                name: "IX_PN_DeliveryPlans_CUST_DLVDATE_PERIOD",
                table: "PN_DeliveryPlans",
                columns: new[] { "CUST", "DLVDATE", "PERIOD" });

            migrationBuilder.CreateIndex(
                name: "IX_PN_DeliveryPlans_CUST_DLVDATE_PERIOD_LINE",
                table: "PN_DeliveryPlans",
                columns: new[] { "CUST", "DLVDATE", "PERIOD", "LINE" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PN_DeliveryPlanCals");

            migrationBuilder.DropTable(
                name: "PN_DeliveryPlanPairInvoices");

            migrationBuilder.DropTable(
                name: "PN_DeliveryPlanPairTags");

            migrationBuilder.DropTable(
                name: "PN_DeliveryPlans");
        }
    }
}
