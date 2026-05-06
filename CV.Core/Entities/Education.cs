namespace CV.Core.Entities;

public class Education
{
	public int Id { get; set; }
	public string Degree { get; set; } = string.Empty;
	public string School { get; set; } = string.Empty;
	public string City { get; set; } = string.Empty;
	public string StartYear { get; set; } = string.Empty;
	public string? EndYear { get; set; }
}