// CV.API/Controllers/ExperiencesController.cs
using CV.Core.DTOs;
using CV.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CV.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExperiencesController : ControllerBase
{
	private readonly IExperienceRepository _repo;

	public ExperiencesController(IExperienceRepository repo) => _repo = repo;

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var experiences = await _repo.GetAllAsync();
		var dtos = experiences.Select(e => new ExperienceDto
		{
			Id = e.Id,
			Company = e.Company,
			Role = e.Role,
			Location = e.Location,
			StartYear = e.StartYear,
			EndYear = e.EndYear,
			Description = e.Description,
			Category = e.Category,
			Details = e.Details.Select(d => new ExperienceDetailDto
			{
				Title = d.Title,
				Content = d.Content
			}).ToList()
		});
		return Ok(dtos);
	}

	[HttpGet("category/{category}")]
	public async Task<IActionResult> GetByCategory(string category)
	{
		var experiences = await _repo.GetByCategoryAsync(category);
		var dtos = experiences.Select(e => new ExperienceDto
		{
			Id = e.Id,
			Company = e.Company,
			Role = e.Role,
			Location = e.Location,
			StartYear = e.StartYear,
			EndYear = e.EndYear,
			Description = e.Description,
			Category = e.Category,
			Details = e.Details.Select(d => new ExperienceDetailDto
			{
				Title = d.Title,
				Content = d.Content
			}).ToList()
		});
		return Ok(dtos);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(int id)
	{
		var e = await _repo.GetByIdAsync(id);
		if (e is null) return NotFound();
		return Ok(new ExperienceDto
		{
			Id = e.Id,
			Company = e.Company,
			Role = e.Role,
			Location = e.Location,
			StartYear = e.StartYear,
			EndYear = e.EndYear,
			Description = e.Description,
			Category = e.Category,
			Details = e.Details.Select(d => new ExperienceDetailDto
			{
				Title = d.Title,
				Content = d.Content
			}).ToList()
		});
	}
}