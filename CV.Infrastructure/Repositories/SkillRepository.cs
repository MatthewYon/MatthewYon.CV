using CV.Core.Entities;
using CV.Core.Interfaces;
using CV.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CV.Infrastructure.Repositories;

public class SkillRepository : ISkillRepository
{
	private readonly AppDbContext _context;

	public SkillRepository(AppDbContext context) => _context = context;

	public async Task<IEnumerable<Skill>> GetAllAsync() =>
		await _context.Skills.OrderBy(s => s.Category).ThenBy(s => s.OrderIndex).ToListAsync();

	public async Task<IEnumerable<Skill>> GetByCategoryAsync(string category) =>
		await _context.Skills
			.Where(s => s.Category == category)
			.OrderBy(s => s.OrderIndex)
			.ToListAsync();
}