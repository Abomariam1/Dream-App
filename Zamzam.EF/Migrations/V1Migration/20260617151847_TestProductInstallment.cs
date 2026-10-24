using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations.V1Migration
{
    /// <inheritdoc />
    public partial class TestProductInstallment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Value",
                table: "ProductInstallments",
                newName: "Balance");

            migrationBuilder.AddColumn<Guid>(
                name: "ProductInstallmentGuid",
                table: "Installments",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductInstallmentGuid",
                table: "Installments");

            migrationBuilder.RenameColumn(
                name: "Balance",
                table: "ProductInstallments",
                newName: "Value");
        }
    }
}
