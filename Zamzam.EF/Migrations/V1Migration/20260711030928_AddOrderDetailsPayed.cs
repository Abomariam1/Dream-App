using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations.V1Migration
{
    /// <inheritdoc />
    public partial class AddOrderDetailsPayed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Payed",
                table: "OrderDetails",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalPrice",
                table: "OrderDetails",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: false,
                computedColumnSql: "([Price] * [Quantity])",
                oldClrType: typeof(decimal),
                oldType: "decimal(9,2)",
                oldPrecision: 9,
                oldScale: 2,
                oldComputedColumnSql: "([Price] * [Quantity]) -[Discount]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Payed",
                table: "OrderDetails");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalPrice",
                table: "OrderDetails",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: false,
                computedColumnSql: "([Price] * [Quantity]) -[Discount]",
                oldClrType: typeof(decimal),
                oldType: "decimal(9,2)",
                oldPrecision: 9,
                oldScale: 2,
                oldComputedColumnSql: "([Price] * [Quantity])");
        }
    }
}
