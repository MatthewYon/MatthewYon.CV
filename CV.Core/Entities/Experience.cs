namespace CV.Core.Entities;

public class Experience
{
	// EF Core reconnaît "Id" automatiquement comme clé primaire
	public int Id { get; set; }

	public string Company { get; set; } = string.Empty;
	public string Role { get; set; } = string.Empty;
	public string Location { get; set; } = string.Empty;
	public string StartYear { get; set; } = string.Empty;
	public string? EndYear { get; set; } // nullable = poste actuel possible
	public string Description { get; set; } = string.Empty;

	// "csharp" ou "unity" — c'est ce qui pilote ton toggle !
	public string Category { get; set; } = "both";

	// Relation 1-N : une expérience a plusieurs détails
	public ICollection<ExperienceDetail> Details { get; set; }
		= new List<ExperienceDetail>();
}