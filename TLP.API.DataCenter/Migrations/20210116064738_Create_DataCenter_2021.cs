using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_DataCenter_2021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EXT_SapMakerMasters",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MakerId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    MakerName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    MakerForUse = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EXT_SapMakerMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PN_CustomerPackingTag_ImportLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Remark = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_CustomerPackingTag_ImportLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QA_InspecMeasuring_ResultTypes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeasuringResultTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TypeInt = table.Column<bool>(type: "bit", nullable: false),
                    TypeDecimal_4Digit = table.Column<bool>(type: "bit", nullable: false),
                    TypeTextFree = table.Column<bool>(type: "bit", nullable: false),
                    TypeList = table.Column<bool>(type: "bit", nullable: false),
                    TypeInt_List = table.Column<bool>(type: "bit", nullable: false),
                    TypeDecimal_4Digit_List = table.Column<bool>(type: "bit", nullable: false),
                    TypeTextFree_List = table.Column<bool>(type: "bit", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifyBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    LastModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_InspecMeasuring_ResultTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QA_InspecTemplate_HeaderImages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocType = table.Column<int>(type: "int", nullable: false),
                    ImageReff = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageBase64 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangeActiveBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ChangeActiveDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_InspecTemplate_HeaderImages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PN_CustomerPackingTag_Headers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Customer = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    ProdYYYYMM = table.Column<int>(type: "int", nullable: false),
                    ProdOrderId = table.Column<long>(type: "bigint", nullable: false),
                    SaleOrderId = table.Column<long>(type: "bigint", nullable: false),
                    CustOrder = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustProductId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    SapProductId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SapProductDescription = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ProductType = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CustomerSeq = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Line = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Shop = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    UniqueRemark = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LotQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RequestQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitPack = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FullPack = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remainpack = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SumPack = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PN_CustomerPackingTag_ImportLogId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_CustomerPackingTag_Headers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PN_CustomerPackingTag_Headers_PN_CustomerPackingTag_ImportLogs_PN_CustomerPackingTag_ImportLogId",
                        column: x => x.PN_CustomerPackingTag_ImportLogId,
                        principalTable: "PN_CustomerPackingTag_ImportLogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_InspecMeasuring_ResultLists",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QA_InspecMeasuring_ResultTypeId = table.Column<long>(type: "bigint", nullable: false),
                    ListSortNum = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifyBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    LastModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_InspecMeasuring_ResultLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_InspecMeasuring_ResultLists_QA_InspecMeasuring_ResultTypes_QA_InspecMeasuring_ResultTypeId",
                        column: x => x.QA_InspecMeasuring_ResultTypeId,
                        principalTable: "QA_InspecMeasuring_ResultTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_InspecMeasuring_Tools",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeasuringToolId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    MeasuringToolName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    QA_InspecMeasuring_ResultTypeId = table.Column<long>(type: "bigint", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifyBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    LastModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_InspecMeasuring_Tools", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_InspecMeasuring_Tools_QA_InspecMeasuring_ResultTypes_QA_InspecMeasuring_ResultTypeId",
                        column: x => x.QA_InspecMeasuring_ResultTypeId,
                        principalTable: "QA_InspecMeasuring_ResultTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_InspecActual_Headers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocType = table.Column<int>(type: "int", nullable: false),
                    QA_InspecTemplateReff = table.Column<long>(type: "bigint", nullable: true),
                    QA_InspecSapIdReff = table.Column<long>(type: "bigint", nullable: true),
                    QA_InspecTemplate_HeaderImageId = table.Column<long>(type: "bigint", nullable: false),
                    SystemGen = table.Column<bool>(type: "bit", nullable: false),
                    SupplierId = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ItemId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ItemType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdentifiStockId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    AqlQuantity = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    InspecDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RoHS_Version = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_InspecActual_Headers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_InspecActual_Headers_QA_InspecTemplate_HeaderImages_QA_InspecTemplate_HeaderImageId",
                        column: x => x.QA_InspecTemplate_HeaderImageId,
                        principalTable: "QA_InspecTemplate_HeaderImages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_InspecTemplate_Headers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocType = table.Column<int>(type: "int", nullable: false),
                    QA_InspecTemplate_HeaderImageId = table.Column<long>(type: "bigint", nullable: false),
                    ItemId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ItemType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RoHS_Version = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangeActiveBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ChangeActiveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChangeActiveRemark = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastModifyBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    LastModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_InspecTemplate_Headers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_InspecTemplate_Headers_QA_InspecTemplate_HeaderImages_QA_InspecTemplate_HeaderImageId",
                        column: x => x.QA_InspecTemplate_HeaderImageId,
                        principalTable: "QA_InspecTemplate_HeaderImages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PN_CustomerPackingTag_GroupPrints",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PN_CustomerPackingTag_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    Month = table.Column<short>(type: "smallint", nullable: false),
                    RunningNumber = table.Column<long>(type: "bigint", nullable: false),
                    QrId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GroupPrintId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Customer = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    RunningNumberForCustomer = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    UniqueForCustomer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LotQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PackQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PageQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PageSplit = table.Column<short>(type: "smallint", nullable: false),
                    PageMax = table.Column<short>(type: "smallint", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PN_CustomerPackingTag_GroupPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PN_CustomerPackingTag_GroupPrints_PN_CustomerPackingTag_Headers_PN_CustomerPackingTag_HeaderId",
                        column: x => x.PN_CustomerPackingTag_HeaderId,
                        principalTable: "PN_CustomerPackingTag_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_InspecActual_TopicDatas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QA_InspecActual_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    GroupLineNumber = table.Column<int>(type: "int", nullable: false),
                    TopicDetail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Min = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    Max = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    QA_InspecMeasuring_ToolId = table.Column<long>(type: "bigint", nullable: false),
                    Value_1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Value_2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Value_3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Value_4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Value_5 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Value_Judgement = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Value_Remark = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_InspecActual_TopicDatas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_InspecActual_TopicDatas_QA_InspecActual_Headers_QA_InspecActual_HeaderId",
                        column: x => x.QA_InspecActual_HeaderId,
                        principalTable: "QA_InspecActual_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QA_InspecActual_TopicDatas_QA_InspecMeasuring_Tools_QA_InspecMeasuring_ToolId",
                        column: x => x.QA_InspecMeasuring_ToolId,
                        principalTable: "QA_InspecMeasuring_Tools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QA_InspecTemplate_Topics",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QA_InspecTemplate_HeaderId = table.Column<long>(type: "bigint", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    GroupLineNumber = table.Column<int>(type: "int", nullable: false),
                    TopicDetail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Min = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    Max = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    QA_InspecMeasuring_ToolId = table.Column<long>(type: "bigint", nullable: false),
                    CreateBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifyBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    LastModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QA_InspecTemplate_Topics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QA_InspecTemplate_Topics_QA_InspecMeasuring_Tools_QA_InspecMeasuring_ToolId",
                        column: x => x.QA_InspecMeasuring_ToolId,
                        principalTable: "QA_InspecMeasuring_Tools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QA_InspecTemplate_Topics_QA_InspecTemplate_Headers_QA_InspecTemplate_HeaderId",
                        column: x => x.QA_InspecTemplate_HeaderId,
                        principalTable: "QA_InspecTemplate_Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EXT_SapMakerMasters_MakerId",
                table: "EXT_SapMakerMasters",
                column: "MakerId",
                unique: true,
                filter: "[MakerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_GroupPrintId",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "GroupPrintId");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_PN_CustomerPackingTag_HeaderId",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "PN_CustomerPackingTag_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_QrId",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "QrId",
                unique: true,
                filter: "[QrId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_UniqueForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                column: "UniqueForCustomer",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_Year_Month_Customer_RunningNumberForCustomer",
                table: "PN_CustomerPackingTag_GroupPrints",
                columns: new[] { "Year", "Month", "Customer", "RunningNumberForCustomer" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_GroupPrints_Year_Month_RunningNumber",
                table: "PN_CustomerPackingTag_GroupPrints",
                columns: new[] { "Year", "Month", "RunningNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_Headers_Customer",
                table: "PN_CustomerPackingTag_Headers",
                column: "Customer");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_Headers_CustProductId_SapProductId",
                table: "PN_CustomerPackingTag_Headers",
                columns: new[] { "CustProductId", "SapProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_Headers_PN_CustomerPackingTag_ImportLogId",
                table: "PN_CustomerPackingTag_Headers",
                column: "PN_CustomerPackingTag_ImportLogId");

            migrationBuilder.CreateIndex(
                name: "IX_PN_CustomerPackingTag_Headers_ProdOrderId",
                table: "PN_CustomerPackingTag_Headers",
                column: "ProdOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecActual_Headers_ItemId",
                table: "QA_InspecActual_Headers",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecActual_Headers_QA_InspecTemplate_HeaderImageId",
                table: "QA_InspecActual_Headers",
                column: "QA_InspecTemplate_HeaderImageId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecActual_TopicDatas_QA_InspecActual_HeaderId_GroupId_GroupLineNumber",
                table: "QA_InspecActual_TopicDatas",
                columns: new[] { "QA_InspecActual_HeaderId", "GroupId", "GroupLineNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecActual_TopicDatas_QA_InspecMeasuring_ToolId",
                table: "QA_InspecActual_TopicDatas",
                column: "QA_InspecMeasuring_ToolId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecMeasuring_ResultLists_QA_InspecMeasuring_ResultTypeId_ListSortNum",
                table: "QA_InspecMeasuring_ResultLists",
                columns: new[] { "QA_InspecMeasuring_ResultTypeId", "ListSortNum" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecMeasuring_Tools_MeasuringToolId",
                table: "QA_InspecMeasuring_Tools",
                column: "MeasuringToolId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecMeasuring_Tools_QA_InspecMeasuring_ResultTypeId",
                table: "QA_InspecMeasuring_Tools",
                column: "QA_InspecMeasuring_ResultTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecTemplate_Headers_ItemId",
                table: "QA_InspecTemplate_Headers",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecTemplate_Headers_QA_InspecTemplate_HeaderImageId",
                table: "QA_InspecTemplate_Headers",
                column: "QA_InspecTemplate_HeaderImageId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecTemplate_Topics_QA_InspecMeasuring_ToolId",
                table: "QA_InspecTemplate_Topics",
                column: "QA_InspecMeasuring_ToolId");

            migrationBuilder.CreateIndex(
                name: "IX_QA_InspecTemplate_Topics_QA_InspecTemplate_HeaderId_GroupId_GroupLineNumber",
                table: "QA_InspecTemplate_Topics",
                columns: new[] { "QA_InspecTemplate_HeaderId", "GroupId", "GroupLineNumber" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EXT_SapMakerMasters");

            migrationBuilder.DropTable(
                name: "PN_CustomerPackingTag_GroupPrints");

            migrationBuilder.DropTable(
                name: "QA_InspecActual_TopicDatas");

            migrationBuilder.DropTable(
                name: "QA_InspecMeasuring_ResultLists");

            migrationBuilder.DropTable(
                name: "QA_InspecTemplate_Topics");

            migrationBuilder.DropTable(
                name: "PN_CustomerPackingTag_Headers");

            migrationBuilder.DropTable(
                name: "QA_InspecActual_Headers");

            migrationBuilder.DropTable(
                name: "QA_InspecMeasuring_Tools");

            migrationBuilder.DropTable(
                name: "QA_InspecTemplate_Headers");

            migrationBuilder.DropTable(
                name: "PN_CustomerPackingTag_ImportLogs");

            migrationBuilder.DropTable(
                name: "QA_InspecMeasuring_ResultTypes");

            migrationBuilder.DropTable(
                name: "QA_InspecTemplate_HeaderImages");
        }
    }
}
