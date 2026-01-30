using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class RemoveUniqueQrIdIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_QA_PackingWeighTags_QrId",
                table: "QA_PackingWeighTags");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_QA_PackingWeighTags_QrId",
                table: "QA_PackingWeighTags",
                column: "QrId",
                unique: true);
        }
    }
}
