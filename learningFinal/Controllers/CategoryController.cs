using learningFinal.Application.Wolverine.Command;
using learningFinal.Application.Wolverine.Query;
using learningFinal.Domain.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace learningFinal.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CategoryController : ControllerBase
	{
		private readonly IMessageBus _bus;

		public CategoryController(IMessageBus bus)
		{
			_bus = bus;
		}
		[HttpPost]
		public async Task<IActionResult> Post(AddCategoryMessage category)
		{
			var result = await _bus.InvokeAsync<bool>(category);
			if (result)
			{
				return Ok(new { Message = "Category added successfully" });
			}
			return BadRequest("Failed to add category");
		}
		[HttpGet]
		public async Task<IActionResult> getCategory()
		{
			var categories = await _bus.InvokeAsync<List<CategoryDto>>(new getCategory());
			if (categories == null) return NotFound("No categories found");
			return Ok(categories);
		}
	}
}
