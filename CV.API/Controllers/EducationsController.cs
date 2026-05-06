// CV.API/Controllers/EducationsController.cs
using CV.Core.DTOs;
using CV.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CV.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EducationsController : ControllerBase
{
	private readonly IEducationRepository _repo;

	public EducationsController(IEducationRepository repo) => _repo = repo;

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var educations = await _repo.GetAllAsync();
		var dtos = educations.Select(e => new EducationDto
		{
			Degree = e.Degree,
			School = e.School,
			City = e.City,
			StartYear = e.StartYear,
			EndYear = e.EndYear
		});
		return Ok(dtos);
	}
}