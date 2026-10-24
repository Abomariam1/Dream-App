using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations.ZamzamDb
{
    /// <inheritdoc />
    public partial class ChangeToProductInstallments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_CustomerInstallmentDetails_CustomerInstallmentDetailsId",
                table: "Installments");

            migrationBuilder.DropTable(
                name: "CustomerInstallmentDetails");

            migrationBuilder.CreateTable(
                name: "ProductInstallments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerInstallmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MonthlyInstalment = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    MonthsOverdue = table.Column<int>(type: "int", nullable: false),
                    TotalInstalments = table.Column<int>(type: "int", nullable: false),
                    InstalmentsPaid = table.Column<int>(type: "int", nullable: false),
                    IsFinished = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", maxLength: 100, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductInstallments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductInstallments_CustomerInstallments_CustomerInstallmentId",
                        column: x => x.CustomerInstallmentId,
                        principalTable: "CustomerInstallments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductInstallments_OrderDetails_OrderDetailId",
                        column: x => x.OrderDetailId,
                        principalTable: "OrderDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductInstallments_CustomerInstallmentId",
                table: "ProductInstallments",
                column: "CustomerInstallmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductInstallments_OrderDetailId",
                table: "ProductInstallments",
                column: "OrderDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_ProductInstallments_CustomerInstallmentDetailsId",
                table: "Installments",
                column: "CustomerInstallmentDetailsId",
                principalTable: "ProductInstallments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_ProductInstallments_CustomerInstallmentDetailsId",
                table: "Installments");

            migrationBuilder.DropTable(
                name: "ProductInstallments");

            migrationBuilder.CreateTable(
                name: "CustomerInstallmentDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerInstallmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InstalmentsPaid = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsFinished = table.Column<bool>(type: "bit", nullable: false),
                    MonthlyInstalment = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    MonthsOverdue = table.Column<int>(type: "int", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    TotalInstalments = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", maxLength: 100, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerInstallmentDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerInstallmentDetails_CustomerInstallments_CustomerInstallmentId",
                        column: x => x.CustomerInstallmentId,
                        principalTable: "CustomerInstallments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerInstallmentDetails_OrderDetails_OrderDetailId",
                        column: x => x.OrderDetailId,
                        principalTable: "OrderDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInstallmentDetails_CustomerInstallmentId",
                table: "CustomerInstallmentDetails",
                column: "CustomerInstallmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInstallmentDetails_OrderDetailId",
                table: "CustomerInstallmentDetails",
                column: "OrderDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_CustomerInstallmentDetails_CustomerInstallmentDetailsId",
                table: "Installments",
                column: "CustomerInstallmentDetailsId",
                principalTable: "CustomerInstallmentDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
