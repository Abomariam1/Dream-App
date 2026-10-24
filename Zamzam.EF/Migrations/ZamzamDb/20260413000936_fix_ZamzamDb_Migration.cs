using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations.ZamzamDb
{
    /// <inheritdoc />
    public partial class fix_ZamzamDb_Migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFinished",
                table: "CustomerInstallments");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastPayment",
                table: "CustomerInstallments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinished",
                table: "CustomerInstallmentDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFinished",
                table: "CustomerInstallmentDetails");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastPayment",
                table: "CustomerInstallments",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<bool>(
                name: "IsFinished",
                table: "CustomerInstallments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
