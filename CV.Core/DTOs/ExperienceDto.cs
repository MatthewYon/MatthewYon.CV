// CV.Core/DTOs/ExperienceDto.cs
namespace CV.Core.DTOs;

public class ExperienceDto
{
	public int Id { get; set; }
	public string Company { get; set; } = string.Empty;
	public string Role { get; set; } = string.Empty;
	public string Location { get; set; } = string.Empty;
	public string StartYear { get; set; } = string.Empty;
	public string? EndYear { get; set; }
	public string Description { get; set; } = string.Empty;
	public string Category { get; set; } = string.Empty;
	public List<ExperienceDetailDto> Details { get; set; } = [];
}

public class ExperienceDetailDto
{
	public string Title { get; set; } = string.Empty;
	public string Content { get; set; } = string.Empty;
}