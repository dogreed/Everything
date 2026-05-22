using learningFinal.Application.IRepository;
using learningFinal.Application.IUnit;
using learningFinal.Application.Wolverine.Command;
using learningFinal.Application.Wolverine.Query;
using learningFinal.Domain.Model;



namespace learningFinal.Application.Wolverine.Handler
{
	public class CategoryHandler
	{
		private readonly IRepositorys<Category> _repository;
		private readonly IUnitofWork _unitofWork;
		public CategoryHandler(IRepositorys<Category> repository, IUnitofWork unitofWork)
		{
			_repository = repository;
			_unitofWork = unitofWork;
		}

		public async Task<bool> Handle(AddCategoryMessage category, CancellationToken ct)
		{
			var command = new Category
			{
				
				categoryName = category.categoryName,
				
			};
			await _repository.Add(command, ct);
			var result = await _unitofWork.SaveChangesAsync(ct);
			return result > 0;
		}

		public async Task<List<CategoryDto>> Handle(getCategory message, CancellationToken ct)
		{
			var categories = await _repository.Get(ct);
			var kk = categories.Select(x => new CategoryDto
			{
				categoryId = x.categoryId,
				categoryName = x.categoryName,
				
			}).ToList();
			return kk;
		}
	}
}
