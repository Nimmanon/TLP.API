using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_DUMPDATA_SAP_ProductData_OS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_ProductData_OS",
                columns: table => new
                {
                    ProductId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductCust = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProductDetail = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductCatId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ProductWeight = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: false),
                    AxPartNo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    UnitCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_ProductData_OS", x => x.ProductId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_ProductData_OS");
        }
    }
}
