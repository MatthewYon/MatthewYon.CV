using CV.Core.Entities;
using CV.Core.Interfaces;
using CV.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CV.Infrastructure.Repositories;

public class EducationRepository : IEducationRepository
{
	private readonly AppDbContext _context;

	public EducationRepository(AppDbContext context) => _context = context;

	public async Task<IEnumerable<Education>> GetAllAsync() =>
		await _context.Educations.OrderByDescending(e => e.StartYear).ToListAsync();
}