// CV.Core/DTOs/ProjectDto.cs
namespace CV.Core.DTOs;

public class ProjectDto
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string Engine { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string? Url { get; set; }
	public string Category { get; set; } = string.Empty;
	public bool IsFeatured { get; set; }
}