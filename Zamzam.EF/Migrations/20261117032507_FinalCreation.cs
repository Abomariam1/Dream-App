using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dream.EF.Migrations
{
    /// <inheritdoc />
    public partial class FinalCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_CustomerInstallments_CustomerInstallmentId",
                table: "Installments");

            migrationBuilder.DropIndex(
                name: "IX_Installments_CustomerInstallmentId",
                table: "Installments");

            migrationBuilder.DropColumn(
                name: "CustomerInstallmentId",
                table: "Installments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CustomerInstallmentId",
                table: "Installments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Installments_CustomerInstallmentId",
                table: "Installments",
                column: "CustomerInstallmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_CustomerInstallments_CustomerInstallmentId",
                table: "Installments",
                column: "CustomerInstallmentId",
                principalTable: "CustomerInstallments",
                principalColumn: "Id");
        }
    }
}
