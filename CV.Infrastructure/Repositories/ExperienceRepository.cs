using CV.Core.Entities;
using CV.Core.Interfaces;
using CV.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CV.Infrastructure.Repositories;

public class ExperienceRepository : IExperienceRepository
{
	private readonly AppDbContext _context;

	// Le DbContext est injecté automatiquement par .NET
	public ExperienceRepository(AppDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<Experience>> GetAllAsync()
	{
		// Include() = JOIN SQL vers ExperienceDetails
		return await _context.Experiences
			.Include(e => e.Details)
			.OrderByDescending(e => e.StartYear)
			.ToListAsync();
	}

	public async Task<IEnumerable<Experience>> GetByCategoryAsync(string category)
	{
		// "both" = apparaît dans les deux modes C# et Unity
		return await _context.Experiences
			.Include(e => e.Details)
			.Where(e => e.Category == category || e.Category == "both")
			.OrderByDescending(e => e.StartYear)
			.ToListAsync();
	}

	public async Task<Experience?> GetByIdAsync(int id)
	{
		return await _context.Experiences
			.Include(e => e.Details)
			.FirstOrDefaultAsync(e => e.Id == id);
	}
}