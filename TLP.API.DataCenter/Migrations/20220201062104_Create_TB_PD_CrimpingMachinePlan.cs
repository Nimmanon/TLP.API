using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace TLP.API.DataCenter.Migrations
{
    public partial class Create_TB_PD_CrimpingMachinePlan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PD_CrimpingMachinePlans",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PriorityIndex = table.Column<int>(type: "int", nullable: false),
                    PlanStatus = table.Column<int>(type: "int", nullable: false),
                    TaskID = table.Column<long>(type: "bigint", nullable: false),
                    ProductionOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cust = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestPlanEND = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Provoke = table.Column<bool>(type: "bit", nullable: false),
                    ProvokeRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Urgent = table.Column<bool>(type: "bit", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_CrimpingMachinePlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PD_CrimpingMachinePlan_Logs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PD_CrimpingMachinePlanId = table.Column<long>(type: "bigint", nullable: false),
                    From_MachineID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    From_PriorityIndex = table.Column<int>(type: "int", nullable: false),
                    To_MachineID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    To_PriorityIndex = table.Column<int>(type: "int", nullable: false),
                    Ohter_Change = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PD_CrimpingMachinePlan_Logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PD_CrimpingMachinePlan_Logs_PD_CrimpingMachinePlans_PD_CrimpingMachinePlanId",
                        column: x => x.PD_CrimpingMachinePlanId,
                        principalTable: "PD_CrimpingMachinePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PD_CrimpingMachinePlan_Logs_PD_CrimpingMachinePlanId",
                table: "PD_CrimpingMachinePlan_Logs",
                column: "PD_CrimpingMachinePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PD_CrimpingMachinePlans_MachineID_PlanStatus",
                table: "PD_CrimpingMachinePlans",
                columns: new[] { "MachineID", "PlanStatus" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PD_CrimpingMachinePlan_Logs");

            migrationBuilder.DropTable(
                name: "PD_CrimpingMachinePlans");
        }
    }
}
