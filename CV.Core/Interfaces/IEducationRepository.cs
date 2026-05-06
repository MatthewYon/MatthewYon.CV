using CV.Core.Entities;

namespace CV.Core.Interfaces;

public interface IEducationRepository
{
	Task<IEnumerable<Education>> GetAllAsync();
}