using learningFinal.Application.IRepository;
using learningFinal.Application.Wolverine.Command;
using learningFinal.Application.Wolverine.Query;
using learningFinal.Domain.Model;

namespace learningFinal.Application.Wolverine.Handler
{


	public class UserHandler
	{
		private readonly IRepositorys<User>  _repository;

		public UserHandler(IRepositorys<User> repository)
		{
			_repository = repository;
		}

		public async Task<bool> Handle (AddUserMessage user, CancellationToken ct)
		{
			var command = new User
			{
				FullName = user.FullName,
				Email = user.Email,
				PhoneNumber = user.PhoneNumber, 
				Gender = user.Gender
				 
			};
			if (command != null)
			{
				await _repository.Add(command, ct);
				return true;
			}
			return false;
		}

		public async Task<List<User>> Handle(getUserMessage message, CancellationToken ct)
		{
			var users = await _repository.Get(ct);
			if (users == null) return null;
			return users;
		}
	}
}
