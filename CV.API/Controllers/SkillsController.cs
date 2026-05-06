using CV.Core.DTOs;
// CV.API/Controllers/SkillsController.cs
using CV.Core.DTOs;
using CV.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CV.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
	private readonly ISkillRepository _repo;

	public SkillsController(ISkillRepository repo) => _repo = repo;

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var skills = await _repo.GetAllAsync();
		var dtos = skills.Select(s => new SkillDto
		{
			Name = s.Name,
			Category = s.Category,
			Level = s.Level,
			OrderIndex = s.OrderIndex
		});
		return Ok(dtos);
	}

	[HttpGet("category/{category}")]
	public async Task<IActionResult> GetByCategory(string category)
	{
		var skills = await _repo.GetByCategoryAsync(category);
		var dtos = skills.Select(s => new SkillDto
		{
			Name = s.Name,
			Category = s.Category,
			Level = s.Level,
			OrderIndex = s.OrderIndex
		});
		return Ok(dtos);
	}
}