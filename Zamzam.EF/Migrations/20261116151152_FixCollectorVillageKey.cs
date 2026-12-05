using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dream.EF.Migrations
{
    /// <inheritdoc />
    public partial class FixCollectorVillageKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CollectorVillages",
                table: "CollectorVillages");

            migrationBuilder.DropIndex(
                name: "IX_CollectorVillages_CollectorId",
                table: "CollectorVillages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CollectorVillages",
                table: "CollectorVillages",
                columns: new[] { "CollectorId", "VillageId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CollectorVillages",
                table: "CollectorVillages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CollectorVillages",
                table: "CollectorVillages",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CollectorVillages_CollectorId",
                table: "CollectorVillages",
                column: "CollectorId");
        }
    }
}
