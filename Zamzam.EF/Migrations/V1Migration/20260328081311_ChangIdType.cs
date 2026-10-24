using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class ChangIdType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Slaves_Masters_MasterId",
                table: "Slaves");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "MaintenanceDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Slaves_Masters_MasterId",
                table: "Slaves",
                column: "MasterId",
                principalTable: "Masters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Slaves_Masters_MasterId",
                table: "Slaves");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "MaintenanceDetails");

            migrationBuilder.AddForeignKey(
                name: "FK_Slaves_Masters_MasterId",
                table: "Slaves",
                column: "MasterId",
                principalTable: "Masters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
