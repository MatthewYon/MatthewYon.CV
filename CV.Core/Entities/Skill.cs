namespace CV.Core.Entities;

public class Skill
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string Category { get; set; } = string.Empty; // "Langages", "Outils"...
	public int Level { get; set; } // 0-100, pour la barre de compétence
	public int OrderIndex { get; set; } // ordre d'affichage
}