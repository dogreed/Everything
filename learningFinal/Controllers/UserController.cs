using learningFinal.Application.Wolverine.Command;
using learningFinal.Application.Wolverine.Query;
using learningFinal.Domain.Model;

using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace learningFinal.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UserController : ControllerBase
	{
		private readonly IMessageBus _messageBus;

		public UserController(IMessageBus messageBus)
		{
			_messageBus = messageBus;
		}

		[HttpPost]
		public async Task<IActionResult> AddUser(AddUserMessage user)
		{
			var result = await _messageBus.InvokeAsync<bool>(user);
			if (result)
			{
				return Ok("User added successfully.");
			}
			else
			{
				return BadRequest("Failed to add user.");
			}
		}
		[HttpGet]

		public async Task<IActionResult> GetUsers()
		{
			var result = await _messageBus.InvokeAsync<List<User>>(new getUserMessage());
			if (result == null)
			{
				return NotFound("No users found.");
			}
			return Ok(result);
		}
	}
}
