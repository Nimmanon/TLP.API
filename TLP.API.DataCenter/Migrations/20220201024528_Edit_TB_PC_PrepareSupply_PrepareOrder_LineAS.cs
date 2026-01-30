using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_TB_PC_PrepareSupply_PrepareOrder_LineAS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OS_PoStatus",
                table: "PC_PrepareSupply_PrepareOrder_LineASs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "PP_IssueStatus",
                table: "PC_PrepareSupply_PrepareOrder_LineASs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PP_ToLine",
                table: "PC_PrepareSupply_PrepareOrder_LineASs",
                type: "nvarchar(max)",
                nullable: true);
          }

        protected override void Down(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.DropColumn(
                name: "OS_PoStatus",
                table: "PC_PrepareSupply_PrepareOrder_LineASs");

            migrationBuilder.DropColumn(
                name: "PP_IssueStatus",
                table: "PC_PrepareSupply_PrepareOrder_LineASs");

            migrationBuilder.DropColumn(
                name: "PP_ToLine",
                table: "PC_PrepareSupply_PrepareOrder_LineASs");
        }
    }
}
