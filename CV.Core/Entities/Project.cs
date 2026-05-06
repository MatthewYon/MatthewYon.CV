namespace CV.Core.Entities;

public class Project
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string Engine { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string? Url { get; set; }
	public string Category { get; set; } = "both";
	public bool IsFeatured { get; set; } = false; // ← nouveau champ
}