using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class ModifyCustomerInstallments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerInstallments_Customers_CustomerId",
                table: "CustomerInstallments");

            migrationBuilder.DropIndex(
                name: "IX_CustomerInstallments_CustomerId",
                table: "CustomerInstallments");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInstallments_CustomerId",
                table: "CustomerInstallments",
                column: "CustomerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerInstallments_Customers_CustomerId",
                table: "CustomerInstallments",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerInstallments_Customers_CustomerId",
                table: "CustomerInstallments");

            migrationBuilder.DropIndex(
                name: "IX_CustomerInstallments_CustomerId",
                table: "CustomerInstallments");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInstallments_CustomerId",
                table: "CustomerInstallments",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerInstallments_Customers_CustomerId",
                table: "CustomerInstallments",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
