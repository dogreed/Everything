using learningFinal.Application.IRepository;
using learningFinal.Application.IUnit;
using learningFinal.Domain.Model;
using learningFinal.Infrastructure.Data;


namespace learningFinal.Application.UnitofWork
{
	public class UnitofWork : IUnitofWork
	{
		public IRepositorys<Category> _repoCategory { get; }
		public IRepositorys<User> _repoUser{ get; }
		private readonly AppDbContext _context;
		public UnitofWork(IRepositorys<Category> repoCategory, AppDbContext context,IRepositorys<User> repoUser)
		{
			_repoCategory = repoCategory;
			_context = context;
			
			_repoUser = repoUser;
		}
		public Task<int> SaveChangesAsync(CancellationToken ct)
		{
			return _context.SaveChangesAsync(ct);
		}



	}
}
