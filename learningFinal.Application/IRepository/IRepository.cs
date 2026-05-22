

using System.Linq.Expressions;

namespace learningFinal.Application.IRepository
{
	public interface IRepositorys<T> where T : class
	{

		Task<T> Add(T entity, CancellationToken ct);
		Task<List<T>> Get(CancellationToken ct);
	
	}
}
