using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class AddField_DeleveredPOLineItem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveredDate",
                table: "DUMPDATA_SAP_PurchaseOrderMonitorings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveredDate",
                table: "DUMPDATA_SAP_ProductionLogOutsourcePOs",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveredDate",
                table: "DUMPDATA_SAP_PurchaseOrderMonitorings");

            migrationBuilder.DropColumn(
                name: "DeliveredDate",
                table: "DUMPDATA_SAP_ProductionLogOutsourcePOs");
        }
    }
}
