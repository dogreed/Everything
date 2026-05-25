using learningFinal.Application.Extension;
using learningFinal.Application.IRepository;
using learningFinal.Application.IUnit;
using learningFinal.Application.Wolverine.Command;
using learningFinal.Application.Wolverine.Query;
using learningFinal.Domain.Model;

namespace learningFinal.Application.Wolverine.Handler
{
	public class ProductHandler
	{

		private readonly IRepositorys<Product> _repo;
		private readonly IUnitofWork _unitofWork;
		public ProductHandler(IRepositorys<Product> repo, IUnitofWork unitofWork)
		{
			_repo = repo;
			_unitofWork = unitofWork;
		}


		public async Task<bool> Handle(AddProductMessage message, CancellationToken ct)
		{
				var product = new Product
				{
					Name = message.Name,
					Description = message.Description,
					Price = message.Price,
					categoryId = message.categoryId
				};
			if (product == null)
			{
				return false;
			}
			await _repo.Add(product, ct);
			await _unitofWork.SaveChangesAsync(ct);
			return true;
		}

		public async Task<List<Product>> Handle(getProduct message, CancellationToken ct)
		{
			var products = await _repo.Get(ct);
			foreach (var product in products)
			{
				product.Price = product.ApplyDiscount();
			}
			return products;
		}
	}
}
