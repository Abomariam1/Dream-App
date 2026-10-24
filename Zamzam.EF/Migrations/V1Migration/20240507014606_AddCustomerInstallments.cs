using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerInstallments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_InstallmentSaleOrders_OrderId",
                table: "Installments");

            migrationBuilder.DropIndex(
                name: "IX_Installments_OrderId",
                table: "Installments");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Installments");

            migrationBuilder.AddColumn<int>(
                name: "InstallmentedSaleOrderId",
                table: "Installments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CustomerInstallments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    IsFinished = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerInstallments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerInstallments_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Installments_InstallmentedSaleOrderId",
                table: "Installments",
                column: "InstallmentedSaleOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInstallments_CustomerId",
                table: "CustomerInstallments",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_InstallmentSaleOrders_InstallmentedSaleOrderId",
                table: "Installments",
                column: "InstallmentedSaleOrderId",
                principalTable: "InstallmentSaleOrders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_InstallmentSaleOrders_InstallmentedSaleOrderId",
                table: "Installments");

            migrationBuilder.DropTable(
                name: "CustomerInstallments");

            migrationBuilder.DropIndex(
                name: "IX_Installments_InstallmentedSaleOrderId",
                table: "Installments");

            migrationBuilder.DropColumn(
                name: "InstallmentedSaleOrderId",
                table: "Installments");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "Installments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Installments_OrderId",
                table: "Installments",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_InstallmentSaleOrders_OrderId",
                table: "Installments",
                column: "OrderId",
                principalTable: "InstallmentSaleOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
