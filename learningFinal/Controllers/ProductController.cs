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
	public class ProductController : ControllerBase
	{
		private readonly IMessageBus _messageBus;
		public ProductController(IMessageBus messageBus)
		{
			_messageBus = messageBus;
		}

		[HttpPost]
		public async Task<IActionResult> AddProduct(AddProductMessage message, CancellationToken ct)
		{
			var result = await _messageBus.InvokeAsync<bool>(message, ct);
			if (result)
			{
				return Ok("Product added successfully");
			}
			return BadRequest("Failed to add product");
		}

		[HttpGet]
		public async Task<IActionResult> GetProducts(CancellationToken ct)
		{
			var products = await _messageBus.InvokeAsync<Product>(new getProduct(), ct);
			return Ok(products);
		}
	}
}
