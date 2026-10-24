using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class ModifyCollectorVillageKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CollectorVillages",
                table: "CollectorVillages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CollectorVillages",
                table: "CollectorVillages",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CollectorVillages_VillageId",
                table: "CollectorVillages",
                column: "VillageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CollectorVillages",
                table: "CollectorVillages");

            migrationBuilder.DropIndex(
                name: "IX_CollectorVillages_VillageId",
                table: "CollectorVillages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CollectorVillages",
                table: "CollectorVillages",
                columns: new[] { "VillageId", "CollectorId" });
        }
    }
}
