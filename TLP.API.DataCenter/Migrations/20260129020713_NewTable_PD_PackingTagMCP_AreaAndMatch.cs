using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class NewTable_PD_PackingTagMCP_AreaAndMatch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PN_PackingTagMCP_MatchAreaPlateNos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PN_PackingTagMCP_AreaHeader_Id = table.Column<long>(type: "bigint", nullable: false),
                    PN_PackingTagMCP_Detail_Id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_PackingTagMCP_MatchAreaPlateNos", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PN_PackingTagMCP_MatchAreaPlateNos");
        }
    }
}
