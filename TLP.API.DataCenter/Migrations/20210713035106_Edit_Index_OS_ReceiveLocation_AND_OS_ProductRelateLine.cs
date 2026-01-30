using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Edit_Index_OS_ReceiveLocation_AND_OS_ProductRelateLine : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OS_ProductRelateLines_ProductId_ShortName_SendToLine",
                table: "OS_ProductRelateLines");

            migrationBuilder.CreateIndex(
                name: "IX_OS_ReceiveLocations_Zone_Location",
                table: "OS_ReceiveLocations",
                columns: new[] { "Zone", "Location" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OS_ProductRelateLines_ProductId_ShortName_SendToLine",
                table: "OS_ProductRelateLines",
                columns: new[] { "ProductId", "ShortName", "SendToLine" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OS_ReceiveLocations_Zone_Location",
                table: "OS_ReceiveLocations");

            migrationBuilder.DropIndex(
                name: "IX_OS_ProductRelateLines_ProductId_ShortName_SendToLine",
                table: "OS_ProductRelateLines");

            migrationBuilder.CreateIndex(
                name: "IX_OS_ProductRelateLines_ProductId_ShortName_SendToLine",
                table: "OS_ProductRelateLines",
                columns: new[] { "ProductId", "ShortName", "SendToLine" });
        }
    }
}
