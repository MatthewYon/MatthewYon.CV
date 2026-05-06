// CV.Core/DTOs/SkillDto.cs
namespace CV.Core.DTOs;

public class SkillDto
{
	public string Name { get; set; } = string.Empty;
	public string Category { get; set; } = string.Empty;
	public int Level { get; set; }
	public int OrderIndex { get; set; }
}