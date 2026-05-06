namespace CV.Core.Entities;

public class ExperienceDetail
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string Content { get; set; } = string.Empty;

	// Clé étrangère vers Experience
	public int ExperienceId { get; set; }

	// Navigation property — EF Core s'en sert pour les JOINs
	public Experience Experience { get; set; } = null!;
}