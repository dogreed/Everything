using learningFinal.Application.IRepository;
using learningFinal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace learningFinal.Infrastructure.Repository
{
	public class Repository<T> : IRepositorys<T> where T : class
	{
		private readonly AppDbContext _context;
		public Repository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<T> Add(T entity, CancellationToken ct) 
		{
			await _context.Set<T>().AddAsync(entity);
	
			return entity;
		}

		public async Task<List<T>> Get(CancellationToken ct)
		{
			return await _context.Set<T>().AsNoTracking()
				.ToListAsync(ct);
		}
		


	}
}
