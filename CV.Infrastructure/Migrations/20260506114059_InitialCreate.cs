using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CV.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Educations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Degree = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    School = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndYear = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Educations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Experiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Experiences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Engine = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExperienceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceDetails_Experiences_ExperienceId",
                        column: x => x.ExperienceId,
                        principalTable: "Experiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Educations",
                columns: new[] { "Id", "City", "Degree", "EndYear", "School", "StartYear" },
                values: new object[,]
                {
                    { 1, "Lens (62)", "Master Informatique — Ingénierie Logiciel pour les Jeux", "2022", "Université d'Artois", "2020" },
                    { 2, "Orléans (45)", "Licence 3 Ingénierie Informatique", "2020", "Université d'Orléans", "2019" },
                    { 3, "Tours (37)", "BTS Informatique", "2019", "Lycée Grandmont", "2017" }
                });

            migrationBuilder.InsertData(
                table: "Experiences",
                columns: new[] { "Id", "Category", "Company", "Description", "EndYear", "Location", "Role", "StartYear" },
                values: new object[] { 1, "both", "Audace Digital Learning", "Conception & développement de Serious Games et simulateurs VR.", "2024", "Douvrin (62)", "Développeur C# / Unity", "2021" });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Category", "Description", "Engine", "Title", "Url" },
                values: new object[,]
                {
                    { 1, "both", "Simulateur VR de formation aux risques électriques.", "Unity", "Sensibilisation risques électriques VR", null },
                    { 2, "both", "4 mini-jeux + algorithme d'association de métier.", "Unity", "Évaluation de compétences métier", null },
                    { 3, "unity", "Bullet-hell / survivor avec systèmes d'upgrades.", "Unreal", "Vampire Survivors-like", null },
                    { 4, "unity", "FPS avec vagues d'ennemis progressives et gestion IA.", "Unreal", "FPS — Système de vagues", null }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Category", "Level", "Name", "OrderIndex" },
                values: new object[,]
                {
                    { 1, "Langages", 95, "C#", 1 },
                    { 2, "Outils", 90, "Unity 3D", 1 },
                    { 3, "Langages", 65, "SQL/MySQL", 3 },
                    { 4, "Outils", 75, "Git", 3 },
                    { 5, "Langages", 55, "C++", 2 }
                });

            migrationBuilder.InsertData(
                table: "ExperienceDetails",
                columns: new[] { "Id", "Content", "ExperienceId", "Title" },
                values: new object[,]
                {
                    { 1, "Systèmes de scénarios modulables pour simulateurs VR.", 1, "Développement Moteur" },
                    { 2, "4 mini-jeux à gameplay variés.", 1, "Game Design & Production" },
                    { 3, "Localisation multilingue (8 langues), QA et débogage.", 1, "Intégration & Qualité" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceDetails_ExperienceId",
                table: "ExperienceDetails",
                column: "ExperienceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Educations");

            migrationBuilder.DropTable(
                name: "ExperienceDetails");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "Experiences");
        }
    }
}
