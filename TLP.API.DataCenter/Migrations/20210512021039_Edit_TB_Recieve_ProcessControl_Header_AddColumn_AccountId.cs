using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_Recieve_ProcessControl_Header_AddColumn_AccountId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                table: "OS_Recieve_ProcessControl_Header",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "OS_Recieve_ProcessControl_Header");
        }
    }
}
