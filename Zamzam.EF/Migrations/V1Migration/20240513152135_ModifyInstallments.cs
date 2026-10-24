using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class ModifyInstallments: Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_Customers_CustomerId",
                table: "Installments");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "Installments",
                newName: "InstallmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_CustomerId",
                table: "Installments",
                newName: "IX_Installments_InstallmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_CustomerInstallments_InstallmentId",
                table: "Installments",
                column: "InstallmentId",
                principalTable: "CustomerInstallments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_CustomerInstallments_InstallmentId",
                table: "Installments");

            migrationBuilder.RenameColumn(
                name: "InstallmentId",
                table: "Installments",
                newName: "CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_InstallmentId",
                table: "Installments",
                newName: "IX_Installments_CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_Customers_CustomerId",
                table: "Installments",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
