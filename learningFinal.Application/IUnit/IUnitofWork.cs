using learningFinal.Application.IRepository;
using learningFinal.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learningFinal.Application.IUnit
{
	public interface IUnitofWork
	{
		IRepositorys<Category> _repoCategory { get; }

		IRepositorys<User> _repoUser { get; }
		Task<int> SaveChangesAsync(CancellationToken ct = default);
	}
}
