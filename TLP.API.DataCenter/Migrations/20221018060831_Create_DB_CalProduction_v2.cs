using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DB_CalProduction_v2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SeqPeriod",
                table: "CAL_SeqProduction_Header",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25);

            migrationBuilder.AddColumn<bool>(
                name: "BomChange",
                table: "CAL_SeqProduction_Header",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CalComplete",
                table: "CAL_SeqProduction_Header",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "WH_Level1",
                table: "CAL_SeqProduction_Header",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "WH_Level1_Dump_Complete",
                table: "CAL_SeqProduction_Header",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "WH_Level2",
                table: "CAL_SeqProduction_Header",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WH_Level2_Dump_Complete",
                table: "CAL_SeqProduction_Header",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BomChange",
                table: "CAL_SeqProduction_Header");

            migrationBuilder.DropColumn(
                name: "CalComplete",
                table: "CAL_SeqProduction_Header");

            migrationBuilder.DropColumn(
                name: "WH_Level1",
                table: "CAL_SeqProduction_Header");

            migrationBuilder.DropColumn(
                name: "WH_Level1_Dump_Complete",
                table: "CAL_SeqProduction_Header");

            migrationBuilder.DropColumn(
                name: "WH_Level2",
                table: "CAL_SeqProduction_Header");

            migrationBuilder.DropColumn(
                name: "WH_Level2_Dump_Complete",
                table: "CAL_SeqProduction_Header");

            migrationBuilder.AlterColumn<string>(
                name: "SeqPeriod",
                table: "CAL_SeqProduction_Header",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25,
                oldNullable: true);
        }
    }
}
