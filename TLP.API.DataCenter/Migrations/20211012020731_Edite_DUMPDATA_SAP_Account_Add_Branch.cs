using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edite_DUMPDATA_SAP_Account_Add_Branch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BranchID",
                table: "DUMPDATA_SAP_Accounts",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BranchName",
                table: "DUMPDATA_SAP_Accounts",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BranchID",
                table: "DUMPDATA_SAP_Accounts");

            migrationBuilder.DropColumn(
                name: "BranchName",
                table: "DUMPDATA_SAP_Accounts");
        }
    }
}
