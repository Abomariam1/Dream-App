using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class ModifyInstallments2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_CustomerInstallments_InstallmentId",
                table: "Installments");

            migrationBuilder.RenameColumn(
                name: "InstallmentId",
                table: "Installments",
                newName: "CustomerInstallmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_InstallmentId",
                table: "Installments",
                newName: "IX_Installments_CustomerInstallmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_CustomerInstallments_CustomerInstallmentId",
                table: "Installments",
                column: "CustomerInstallmentId",
                principalTable: "CustomerInstallments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_CustomerInstallments_CustomerInstallmentId",
                table: "Installments");

            migrationBuilder.RenameColumn(
                name: "CustomerInstallmentId",
                table: "Installments",
                newName: "InstallmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_CustomerInstallmentId",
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
    }
}
