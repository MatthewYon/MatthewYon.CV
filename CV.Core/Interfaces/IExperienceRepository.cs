using CV.Core.Entities;

namespace CV.Core.Interfaces;

public interface IExperienceRepository
{
	// Task = méthode asynchrone (non-bloquante)
	// IEnumerable = une liste en lecture seule
	Task<IEnumerable<Experience>> GetAllAsync();
	Task<IEnumerable<Experience>> GetByCategoryAsync(string category);
	Task<Experience?> GetByIdAsync(int id);
}