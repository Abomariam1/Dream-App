using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class modifyKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Slaves_Masters_FkId",
                table: "Slaves");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Slaves",
                table: "Slaves");

            migrationBuilder.DropIndex(
                name: "IX_Slaves_FkId",
                table: "Slaves");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Masters",
                table: "Masters");

            //migrationBuilder.AlterColumn<int>(
            //    name: "Id",
            //    table: "Slaves",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int")
            //    .OldAnnotation("SqlServer:Identity", "1, 1");

            //migrationBuilder.AlterColumn<int>(
            //    name: "Id",
            //    table: "Masters",
            //    type: "int",
            //    nullable: false,
            //    oldClrType: typeof(int),
            //    oldType: "int")
            //    .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Slaves",
                table: "Slaves",
                column: "EntityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Masters",
                table: "Masters",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Slaves_MasterId",
                table: "Slaves",
                column: "MasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Slaves_Masters_MasterId",
                table: "Slaves",
                column: "MasterId",
                principalTable: "Masters",
                principalColumn: "EntityId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Slaves_Masters_MasterId",
                table: "Slaves");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Slaves",
                table: "Slaves");

            migrationBuilder.DropIndex(
                name: "IX_Slaves_MasterId",
                table: "Slaves");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Masters",
                table: "Masters");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Slaves",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Masters",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Slaves",
                table: "Slaves",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Masters",
                table: "Masters",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Slaves_FkId",
                table: "Slaves",
                column: "FkId");

            migrationBuilder.AddForeignKey(
                name: "FK_Slaves_Masters_FkId",
                table: "Slaves",
                column: "FkId",
                principalTable: "Masters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
