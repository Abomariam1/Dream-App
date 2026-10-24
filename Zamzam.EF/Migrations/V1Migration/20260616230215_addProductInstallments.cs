using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations.V1Migration
{
    /// <inheritdoc />
    public partial class addProductInstallments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductInstallmentId",
                table: "Installments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProductInstallments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerInstallmentId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    PayedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                });

            migrationBuilder.CreateIndex(
                name: "IX_Installments_ProductInstallmentId",
                table: "Installments",
                column: "ProductInstallmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductInstallments_CustomerInstallmentId",
                table: "ProductInstallments",
                column: "CustomerInstallmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_ProductInstallments_ProductInstallmentId",
                table: "Installments",
                column: "ProductInstallmentId",
                principalTable: "ProductInstallments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_ProductInstallments_ProductInstallmentId",
                table: "Installments");

            migrationBuilder.DropTable(
                name: "ProductInstallments");

            migrationBuilder.DropIndex(
                name: "IX_Installments_ProductInstallmentId",
                table: "Installments");

            migrationBuilder.DropColumn(
                name: "ProductInstallmentId",
                table: "Installments");
        }
    }
}
