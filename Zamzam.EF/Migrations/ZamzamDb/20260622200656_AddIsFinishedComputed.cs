using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations.ZamzamDb
{
    /// <inheritdoc />
    public partial class AddIsFinishedComputed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsFinished",
                table: "ProductInstallments",
                type: "bit",
                nullable: false,
                computedColumnSql: "CASE WHEN [InstalmentsPaid] >= [TotalInstalments] THEN 1 ELSE 0 END",
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsFinished",
                table: "ProductInstallments",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldComputedColumnSql: "CASE WHEN [InstalmentsPaid] >= [TotalInstalments] THEN 1 ELSE 0 END");
        }
    }
}
