using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_OS_ProductRelateLines : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OS_ProductRelateLines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SendToLine = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OS_ProductRelateLines", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OS_ProductRelateLines_ProductId_ShortName_SendToLine",
                table: "OS_ProductRelateLines",
                columns: new[] { "ProductId", "ShortName", "SendToLine" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OS_ProductRelateLines");
        }
    }
}
