using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DUMPDATA_SAP_TmpTaskOrders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DUMPDATA_SAP_TmpTaskOrders",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderID = table.Column<long>(type: "bigint", nullable: false),
                    OrderStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    OutputProductID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    OutputProductText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    TaskID = table.Column<long>(type: "bigint", nullable: false),
                    OperationType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    TaskStatus = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    InputProductID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    InputProductText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ResourceID = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ResourceText = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    PlaneQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ConfirmQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OpenQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DUMPDATA_SAP_TmpTaskOrders", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DUMPDATA_SAP_TmpTaskOrders");
        }
    }
}
