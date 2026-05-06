using CV.Core.Entities;
using CV.Core.Interfaces;
using CV.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CV.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
	private readonly AppDbContext _context;

	public ProjectRepository(AppDbContext context) => _context = context;

	public async Task<IEnumerable<Project>> GetAllAsync() =>
		await _context.Projects.OrderBy(p => p.Engine).ToListAsync();

	public async Task<IEnumerable<Project>> GetByCategoryAsync(string category) =>
		await _context.Projects
			.Where(p => p.Category == category || p.Category == "both")
			.OrderBy(p => p.Engine)
			.ToListAsync();

	public async Task<Project?> GetByIdAsync(int id) =>
		await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);
}