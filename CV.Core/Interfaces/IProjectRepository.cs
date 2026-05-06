using CV.Core.Entities;

namespace CV.Core.Interfaces;

public interface IProjectRepository
{
	Task<IEnumerable<Project>> GetAllAsync();
	Task<IEnumerable<Project>> GetByCategoryAsync(string category);
	Task<Project?> GetByIdAsync(int id);
}