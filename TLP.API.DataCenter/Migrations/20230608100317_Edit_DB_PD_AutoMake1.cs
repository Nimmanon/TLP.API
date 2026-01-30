using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_DB_PD_AutoMake1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "PD_AutoMake_Details",
                type: "decimal(26,14)",
                precision: 26,
                scale: 14,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(16,14)",
                oldPrecision: 16,
                oldScale: 14);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "PD_AutoMake_Details",
                type: "decimal(16,14)",
                precision: 16,
                scale: 14,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(26,14)",
                oldPrecision: 26,
                oldScale: 14);
        }
    }
}
