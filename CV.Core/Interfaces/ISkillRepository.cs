using CV.Core.Entities;

namespace CV.Core.Interfaces;

public interface ISkillRepository
{
	Task<IEnumerable<Skill>> GetAllAsync();
	Task<IEnumerable<Skill>> GetByCategoryAsync(string category);
}