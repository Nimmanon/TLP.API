using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_Field_Sample : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SAP_TransferConfirmationDate",
                table: "PN_RouteCard_Headers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SampleConfirmedQty",
                table: "PN_RouteCard_ConfirmationDetails",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SAP_TransferConfirmationDate",
                table: "PN_RouteCard_Headers");

            migrationBuilder.DropColumn(
                name: "SampleConfirmedQty",
                table: "PN_RouteCard_ConfirmationDetails");
        }
    }
}
