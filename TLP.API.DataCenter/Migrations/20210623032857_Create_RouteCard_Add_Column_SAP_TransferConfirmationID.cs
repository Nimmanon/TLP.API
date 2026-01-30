using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_RouteCard_Add_Column_SAP_TransferConfirmationID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SAP_TransferConfirmationID",
                table: "PN_RouteCard_Headers",
                type: "bigint",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SAP_TransferConfirmationID",
                table: "PN_RouteCard_Headers");
        }
    }
}
