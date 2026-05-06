using CV.Core.Entities;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace CV.Infrastructure.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

	// Chaque DbSet = une table dans ta base de données
	public DbSet<Experience> Experiences { get; set; }
	public DbSet<ExperienceDetail> ExperienceDetails { get; set; }
	public DbSet<Project> Projects { get; set; }
	public DbSet<Skill> Skills { get; set; }
	public DbSet<Education> Educations { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		// Configuration de la relation Experience → ExperienceDetail
		modelBuilder.Entity<Experience>()
			.HasMany(e => e.Details)
			.WithOne(d => d.Experience)
			.HasForeignKey(d => d.ExperienceId)
			.OnDelete(DeleteBehavior.Cascade);

		// Seed data — tes données pré-chargées au démarrage
		modelBuilder.Entity<Experience>().HasData(
			new Experience
			{
				Id = 1,
				Company = "Audace Digital Learning",
				Role = "Développeur C# / Unity",
				Location = "Douvrin (62)",
				StartYear = "2021",
				EndYear = "2024",
				Description = "Conception & développement de Serious Games et simulateurs VR.",
				Category = "both"
			}
		);

		modelBuilder.Entity<ExperienceDetail>().HasData(
			new ExperienceDetail { Id = 1, ExperienceId = 1, Title = "Développement Moteur", Content = "Systèmes de scénarios modulables pour simulateurs VR." },
			new ExperienceDetail { Id = 2, ExperienceId = 1, Title = "Game Design & Production", Content = "4 mini-jeux à gameplay variés." },
			new ExperienceDetail { Id = 3, ExperienceId = 1, Title = "Intégration & Qualité", Content = "Localisation multilingue (8 langues), QA et débogage." }
		);

		modelBuilder.Entity<Skill>().HasData(
			new Skill { Id = 1, Name = "C#", Category = "Langages", Level = 95, OrderIndex = 1 },
			new Skill { Id = 2, Name = "Unity 3D", Category = "Outils", Level = 90, OrderIndex = 1 },
			new Skill { Id = 3, Name = "SQL/MySQL", Category = "Langages", Level = 65, OrderIndex = 3 },
			new Skill { Id = 4, Name = "Git", Category = "Outils", Level = 75, OrderIndex = 3 },
			new Skill { Id = 5, Name = "C++", Category = "Langages", Level = 55, OrderIndex = 2 }
		);

		modelBuilder.Entity<Education>().HasData(
			new Education { Id = 1, Degree = "Master Informatique — Ingénierie Logiciel pour les Jeux", School = "Université d'Artois", City = "Lens (62)", StartYear = "2020", EndYear = "2022" },
			new Education { Id = 2, Degree = "Licence 3 Ingénierie Informatique", School = "Université d'Orléans", City = "Orléans (45)", StartYear = "2019", EndYear = "2020" },
			new Education { Id = 3, Degree = "BTS Informatique", School = "Lycée Grandmont", City = "Tours (37)", StartYear = "2017", EndYear = "2019" }
		);

		modelBuilder.Entity<Project>().HasData(
			new Project { Id = 1, Title = "Age of V-Empire", Engine = "Unity", Description = "Jeu personnel mêlant les mécaniques de Vampire Survivors et Age of Empires. Progression à travers différentes ères historiques, gestion de ressources et combat bullet-hell. Projet en cours de développement.", Url = null, Category = "both", IsFeatured = true },
			new Project { Id = 2, Title = "Goblin Survivor", Engine = "Unreal Engine 5", Description = "Premier projet personnel sur UE5, inspiré de Vampire Survivors. Gameplay bullet-hell avec système de progression et d'upgrades. En développement.", Url = "https://matthewyon.itch.io/goblin-survivor", Category = "both", IsFeatured = false },
			new Project { Id = 3, Title = "FPSurvival", Engine = "Unreal Engine 5", Description = "FPS avec système de vagues d'ennemis progressives. Prototype développé dans le cadre d'un cours Zenva Academy.", Url = "https://matthewyon.itch.io/fpsurvival", Category = "both", IsFeatured = false },
			new Project { Id = 4, Title = "Farmland", Engine = "Unreal Engine 5", Description = "Prototype de simulation de ferme avec système économique. Réalisé en suivant un cours Zenva Academy.", Url = "https://matthewyon.itch.io/farmland", Category = "both", IsFeatured = false },
			new Project { Id = 5, Title = "Hit the Barrels", Engine = "Unreal Engine", Description = "Mini-jeu FPS pour apprendre les bases d'Unreal Engine via un cours GameDev.tv. 20 balles pour toucher un maximum de barils.", Url = "https://matthewyon.itch.io/hit-the-barrels", Category = "both", IsFeatured = false },
			new Project { Id = 6, Title = "Évaluation de compétences métier", Engine = "Unity", Description = "4 mini-jeux d'évaluation + algorithme d'association de métier basé sur analyse de résultats.", Url = "https://play.google.com/store/apps/details?id=com.UIMM.Fabrique4_0LeJeu&hl=fr_CA&pli=1", Category = "both", IsFeatured = false },
			new Project { Id = 7, Title = "Simulateur VR — Risques électriques", Engine = "Unity", Description = "Environnement VR de sensibilisation aux dangers électriques avec scénarios modulables.", Url = "https://www.audace-digital-learning.fr/actualite/formation-immersive/renault-simulateurs-formation-risques-electriques/", Category = "both", IsFeatured = false },
			new Project { Id = 8, Title = "Sensibilisation cybersécurité VR", Engine = "Unity", Description = "Outil de formation immersif en VR sur les bonnes pratiques de cybersécurité.", Url = "https://www.audace-digital-learning.fr/realisation/naval-group-serious-game-cybersecurite/", Category = "both", IsFeatured = false },
			new Project { Id = 9, Title = "Outil thérapeutique VR", Engine = "Unity", Description = "Application VR à visée thérapeutique avec gameplay adapté aux besoins cliniques.", Url = "https://www.audace-digital-learning.fr/realisation/vertexa-serious-game-immersif-therapeutique/", Category = "both", IsFeatured = false }
		);
	}
}