using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFeaturedProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsFeatured",
                table: "Projects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "IsFeatured", "Title" },
                values: new object[] { "Jeu personnel mêlant les mécaniques de Vampire Survivors et Age of Empires. Progression à travers différentes ères historiques, gestion de ressources et combat bullet-hell. Projet en cours de développement.", true, "Age of V-Empire" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Engine", "IsFeatured", "Title", "Url" },
                values: new object[] { "Premier projet personnel sur UE5, inspiré de Vampire Survivors. Gameplay bullet-hell avec système de progression et d'upgrades. En développement.", "Unreal Engine 5", false, "Goblin Survivor", "https://matthewyon.itch.io/goblin-survivor" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "Engine", "IsFeatured", "Title", "Url" },
                values: new object[] { "both", "FPS avec système de vagues d'ennemis progressives. Prototype développé dans le cadre d'un cours Zenva Academy.", "Unreal Engine 5", false, "FPSurvival", "https://matthewyon.itch.io/fpsurvival" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Description", "Engine", "IsFeatured", "Title", "Url" },
                values: new object[] { "both", "Prototype de simulation de ferme avec système économique. Réalisé en suivant un cours Zenva Academy.", "Unreal Engine 5", false, "Farmland", "https://matthewyon.itch.io/farmland" });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Category", "Description", "Engine", "IsFeatured", "Title", "Url" },
                values: new object[,]
                {
                    { 5, "both", "Mini-jeu FPS pour apprendre les bases d'Unreal Engine via un cours GameDev.tv. 20 balles pour toucher un maximum de barils.", "Unreal Engine", false, "Hit the Barrels", "https://matthewyon.itch.io/hit-the-barrels" },
                    { 6, "both", "4 mini-jeux d'évaluation + algorithme d'association de métier basé sur analyse de résultats.", "Unity", false, "Évaluation de compétences métier", null },
                    { 7, "both", "Environnement VR de sensibilisation aux dangers électriques avec scénarios modulables.", "Unity", false, "Simulateur VR — Risques électriques", null },
                    { 8, "both", "Outil de formation immersif en VR sur les bonnes pratiques de cybersécurité.", "Unity", false, "Sensibilisation cybersécurité VR", null },
                    { 9, "both", "Application VR à visée thérapeutique avec gameplay adapté aux besoins cliniques.", "Unity", false, "Outil thérapeutique VR", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DropColumn(
                name: "IsFeatured",
                table: "Projects");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Title" },
                values: new object[] { "Simulateur VR de formation aux risques électriques.", "Sensibilisation risques électriques VR" });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Engine", "Title", "Url" },
                values: new object[] { "4 mini-jeux + algorithme d'association de métier.", "Unity", "Évaluation de compétences métier", null });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "Engine", "Title", "Url" },
                values: new object[] { "unity", "Bullet-hell / survivor avec systèmes d'upgrades.", "Unreal", "Vampire Survivors-like", null });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Description", "Engine", "Title", "Url" },
                values: new object[] { "unity", "FPS avec vagues d'ennemis progressives et gestion IA.", "Unreal", "FPS — Système de vagues", null });
        }
    }
}
