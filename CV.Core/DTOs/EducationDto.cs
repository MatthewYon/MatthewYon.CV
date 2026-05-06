// CV.Core/DTOs/EducationDto.cs
namespace CV.Core.DTOs;

public class EducationDto
{
	public string Degree { get; set; } = string.Empty;
	public string School { get; set; } = string.Empty;
	public string City { get; set; } = string.Empty;
	public string StartYear { get; set; } = string.Empty;
	public string? EndYear { get; set; }
}