using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_QA_Problem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QA_Problem_Headers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocId = table.Column<long>(type: "bigint", nullable: false),
                    Reff_OS_Recieve_DocLine_DocId = table.Column<long>(type: "bigint", nullable: true),
                    Reff_OS_Recieve_ProcessControl_Header_DocId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    ProductionOrder = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    DocType = table.Column<int>(type: "int", nullable: false),
                    DocStatus = table.Column<int>(type: "int", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Pass = table.Column<bool>(type: "bit", nullable: false),
                    PassBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PassDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_Headers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_Lists",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProblemGroup = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProblemName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_Lists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_RunningNumberLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Customer = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    RunningNumberText = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_RunningNumberLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_DocLine_LossMatPickings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    QA_Problem_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Cause = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LossBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Pass = table.Column<bool>(type: "bit", nullable: false),
                    PassBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PassDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_DocLine_LossMatPickings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_Problem_DocLine_LossMatPickings_QA_Problem_Headers_QA_Problem_HeaderId",
                        column: x => x.QA_Problem_HeaderId,
                        principalTable: "QA_Problem_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_DocLine_Ngs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    QA_Problem_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    NgQty = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    PriceOfOverHead_Hours = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    PriceOfStartCost_Fix = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TotalServicelCost = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TotalMaterialCost = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TotalfineCost = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Pass = table.Column<bool>(type: "bit", nullable: false),
                    PassBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PassDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_DocLine_Ngs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_Problem_DocLine_Ngs_QA_Problem_Headers_QA_Problem_HeaderId",
                        column: x => x.QA_Problem_HeaderId,
                        principalTable: "QA_Problem_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_DocLine_Returns",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    QA_Problem_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SO = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    ProductionOrder = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    ProductId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    AccountId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ReturnQty = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    PoCreateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PO = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    OldDue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NewDue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ReceiveBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Pass = table.Column<bool>(type: "bit", nullable: false),
                    PassBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PassDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_DocLine_Returns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_Problem_DocLine_Returns_QA_Problem_Headers_QA_Problem_HeaderId",
                        column: x => x.QA_Problem_HeaderId,
                        principalTable: "QA_Problem_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_DocLine_LossMatPickingLines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QA_Problem_DocLine_LossMatPickingId = table.Column<long>(type: "bigint", nullable: false),
                    LineNum = table.Column<int>(type: "int", nullable: false),
                    MatType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    MatId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    MatName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    OriginPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    EditPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: true),
                    Qty = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_DocLine_LossMatPickingLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_Problem_DocLine_LossMatPickingLines_QA_Problem_DocLine_LossMatPickings_QA_Problem_DocLine_LossMatPickingId",
                        column: x => x.QA_Problem_DocLine_LossMatPickingId,
                        principalTable: "QA_Problem_DocLine_LossMatPickings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_DocLine_NgFines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QA_Problem_DocLine_NgId = table.Column<long>(type: "bigint", nullable: false),
                    FineType = table.Column<int>(type: "int", nullable: false),
                    FineQty = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    FineUnitPrice = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_DocLine_NgFines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_Problem_DocLine_NgFines_QA_Problem_DocLine_Ngs_QA_Problem_DocLine_NgId",
                        column: x => x.QA_Problem_DocLine_NgId,
                        principalTable: "QA_Problem_DocLine_Ngs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_DocLine_NgLines",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QA_Problem_DocLine_NgId = table.Column<long>(type: "bigint", nullable: false),
                    QA_Problem_ListId = table.Column<long>(type: "bigint", nullable: false),
                    DetailNgQty = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    FixIn = table.Column<int>(type: "int", nullable: false),
                    FixPass = table.Column<bool>(type: "bit", nullable: false),
                    FixPassBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_DocLine_NgLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_Problem_DocLine_NgLines_QA_Problem_DocLine_Ngs_QA_Problem_DocLine_NgId",
                        column: x => x.QA_Problem_DocLine_NgId,
                        principalTable: "QA_Problem_DocLine_Ngs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QA_Problem_DocLine_NgLines_QA_Problem_Lists_QA_Problem_ListId",
                        column: x => x.QA_Problem_ListId,
                        principalTable: "QA_Problem_Lists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_Problem_DocLine_NgTasks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QA_Problem_DocLine_NgId = table.Column<long>(type: "bigint", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CalTime = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalTime = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaskQty = table.Column<decimal>(type: "decimal(14,4)", precision: 14, scale: 4, nullable: false),
                    TaskBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_Problem_DocLine_NgTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_Problem_DocLine_NgTasks_QA_Problem_DocLine_Ngs_QA_Problem_DocLine_NgId",
                        column: x => x.QA_Problem_DocLine_NgId,
                        principalTable: "QA_Problem_DocLine_Ngs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_LossMatPickingLines_QA_Problem_DocLine_LossMatPickingId_LineNum",
                table: "QA_Problem_DocLine_LossMatPickingLines",
                columns: new[] { "QA_Problem_DocLine_LossMatPickingId", "LineNum" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_LossMatPickings_DocId",
                table: "QA_Problem_DocLine_LossMatPickings",
                column: "DocId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_LossMatPickings_QA_Problem_HeaderId",
                table: "QA_Problem_DocLine_LossMatPickings",
                column: "QA_Problem_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_NgFines_QA_Problem_DocLine_NgId",
                table: "QA_Problem_DocLine_NgFines",
                column: "QA_Problem_DocLine_NgId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_NgLines_QA_Problem_DocLine_NgId",
                table: "QA_Problem_DocLine_NgLines",
                column: "QA_Problem_DocLine_NgId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_NgLines_QA_Problem_ListId",
                table: "QA_Problem_DocLine_NgLines",
                column: "QA_Problem_ListId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_Ngs_DocId",
                table: "QA_Problem_DocLine_Ngs",
                column: "DocId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_Ngs_QA_Problem_HeaderId",
                table: "QA_Problem_DocLine_Ngs",
                column: "QA_Problem_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_NgTasks_QA_Problem_DocLine_NgId",
                table: "QA_Problem_DocLine_NgTasks",
                column: "QA_Problem_DocLine_NgId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_Returns_DocId",
                table: "QA_Problem_DocLine_Returns",
                column: "DocId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_DocLine_Returns_QA_Problem_HeaderId",
                table: "QA_Problem_DocLine_Returns",
                column: "QA_Problem_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_Headers_DocId",
                table: "QA_Problem_Headers",
                column: "DocId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_Lists_ProblemGroup_ProblemName",
                table: "QA_Problem_Lists",
                columns: new[] { "ProblemGroup", "ProblemName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_Problem_RunningNumberLogs_Customer_Year_Month_RunningNumber_RunningNumberText",
                table: "QA_Problem_RunningNumberLogs",
                columns: new[] { "Customer", "Year", "Month", "RunningNumber", "RunningNumberText" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QA_Problem_DocLine_LossMatPickingLines");

            migrationBuilder.DropTable(
                name: "QA_Problem_DocLine_NgFines");

            migrationBuilder.DropTable(
                name: "QA_Problem_DocLine_NgLines");

            migrationBuilder.DropTable(
                name: "QA_Problem_DocLine_NgTasks");

            migrationBuilder.DropTable(
                name: "QA_Problem_DocLine_Returns");

            migrationBuilder.DropTable(
                name: "QA_Problem_RunningNumberLogs");

            migrationBuilder.DropTable(
                name: "QA_Problem_DocLine_LossMatPickings");

            migrationBuilder.DropTable(
                name: "QA_Problem_Lists");

            migrationBuilder.DropTable(
                name: "QA_Problem_DocLine_Ngs");

            migrationBuilder.DropTable(
                name: "QA_Problem_Headers");
        }
    }
}
