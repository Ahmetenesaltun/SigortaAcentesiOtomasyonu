using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SigortaPro.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class PoliceYenileme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OncekiPoliceId",
                table: "Policeler",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Policeler",
                keyColumn: "Id",
                keyValue: 1,
                column: "OncekiPoliceId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Policeler",
                keyColumn: "Id",
                keyValue: 2,
                column: "OncekiPoliceId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Policeler",
                keyColumn: "Id",
                keyValue: 3,
                column: "OncekiPoliceId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Policeler",
                keyColumn: "Id",
                keyValue: 4,
                column: "OncekiPoliceId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Policeler_OncekiPoliceId",
                table: "Policeler",
                column: "OncekiPoliceId",
                unique: true,
                filter: "[OncekiPoliceId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Policeler_Policeler_OncekiPoliceId",
                table: "Policeler",
                column: "OncekiPoliceId",
                principalTable: "Policeler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Policeler_Policeler_OncekiPoliceId",
                table: "Policeler");

            migrationBuilder.DropIndex(
                name: "IX_Policeler_OncekiPoliceId",
                table: "Policeler");

            migrationBuilder.DropColumn(
                name: "OncekiPoliceId",
                table: "Policeler");
        }
    }
}
