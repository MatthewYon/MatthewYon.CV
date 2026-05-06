using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReseedProjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 6,
                column: "Url",
                value: "https://play.google.com/store/apps/details?id=com.UIMM.Fabrique4_0LeJeu&hl=fr_CA&pli=1");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 7,
                column: "Url",
                value: "https://www.audace-digital-learning.fr/actualite/formation-immersive/renault-simulateurs-formation-risques-electriques/");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 8,
                column: "Url",
                value: "https://www.audace-digital-learning.fr/realisation/naval-group-serious-game-cybersecurite/");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 9,
                column: "Url",
                value: "https://www.audace-digital-learning.fr/realisation/vertexa-serious-game-immersif-therapeutique/");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 6,
                column: "Url",
                value: null);

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 7,
                column: "Url",
                value: null);

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 8,
                column: "Url",
                value: null);

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 9,
                column: "Url",
                value: null);
        }
    }
}
