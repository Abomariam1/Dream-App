using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesTeam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallmentSaleOrders_Customers_CustomerId",
                table: "InstallmentSaleOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_InstallmentSaleOrders_Orders_Id",
                table: "InstallmentSaleOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Maintenances_Orders_OrderId",
                table: "Maintenances");

            migrationBuilder.DropForeignKey(
                name: "FK_Maintenances_SaleOrders_SaleOrderId",
                table: "Maintenances");

            migrationBuilder.DropIndex(
                name: "IX_Maintenances_SaleOrderId",
                table: "Maintenances");

            migrationBuilder.DropIndex(
                name: "IX_InstallmentSaleOrders_CustomerId",
                table: "InstallmentSaleOrders");

            migrationBuilder.DropColumn(
                name: "SaleOrderId",
                table: "Maintenances");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "InstallmentSaleOrders");

            migrationBuilder.DropColumn(
                name: "IsReturned",
                table: "InstallmentSaleOrders");

            migrationBuilder.CreateTable(
                name: "SalesTeam",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesTeam", x => new { x.OrderId, x.EmployeeId });
                    table.ForeignKey(
                        name: "FK_SalesTeam_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesTeam_SaleOrders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "SaleOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesTeam_EmployeeId",
                table: "SalesTeam",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallmentSaleOrders_SaleOrders_Id",
                table: "InstallmentSaleOrders",
                column: "Id",
                principalTable: "SaleOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Maintenances_SaleOrders_OrderId",
                table: "Maintenances",
                column: "OrderId",
                principalTable: "SaleOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallmentSaleOrders_SaleOrders_Id",
                table: "InstallmentSaleOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Maintenances_SaleOrders_OrderId",
                table: "Maintenances");

            migrationBuilder.DropTable(
                name: "SalesTeam");

            migrationBuilder.AddColumn<int>(
                name: "SaleOrderId",
                table: "Maintenances",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "InstallmentSaleOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsReturned",
                table: "InstallmentSaleOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Maintenances_SaleOrderId",
                table: "Maintenances",
                column: "SaleOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentSaleOrders_CustomerId",
                table: "InstallmentSaleOrders",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallmentSaleOrders_Customers_CustomerId",
                table: "InstallmentSaleOrders",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstallmentSaleOrders_Orders_Id",
                table: "InstallmentSaleOrders",
                column: "Id",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Maintenances_Orders_OrderId",
                table: "Maintenances",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Maintenances_SaleOrders_SaleOrderId",
                table: "Maintenances",
                column: "SaleOrderId",
                principalTable: "SaleOrders",
                principalColumn: "Id");
        }
    }
}
