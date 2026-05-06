// CV.API/Controllers/ProjectsController.cs
using CV.Core.DTOs;
using CV.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CV.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
	private readonly IProjectRepository _repo;

	public ProjectsController(IProjectRepository repo) => _repo = repo;

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var projects = await _repo.GetAllAsync();
		var dtos = projects.Select(p => new ProjectDto
		{
			Id = p.Id,
			Title = p.Title,
			Engine = p.Engine,
			Description = p.Description,
			Url = p.Url,
			Category = p.Category,
			IsFeatured = p.IsFeatured
		});
		return Ok(dtos);
	}

	[HttpGet("category/{category}")]
	public async Task<IActionResult> GetByCategory(string category)
	{
		var projects = await _repo.GetByCategoryAsync(category);
		var dtos = projects.Select(p => new ProjectDto
		{
			Id = p.Id,
			Title = p.Title,
			Engine = p.Engine,
			Description = p.Description,
			Url = p.Url,
			Category = p.Category,
			IsFeatured = p.IsFeatured
		});
		return Ok(dtos);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(int id)
	{
		var p = await _repo.GetByIdAsync(id);
		if (p is null) return NotFound();
		return Ok(new ProjectDto
		{
			Id = p.Id,
			Title = p.Title,
			Engine = p.Engine,
			Description = p.Description,
			Url = p.Url,
			Category = p.Category,
			IsFeatured = p.IsFeatured
		});
	}
}