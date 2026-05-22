
namespace learningFinal.Domain.Model
{
	public class Category
	{
		public int categoryId { get; set; }
		public string? categoryName { get; set; }

		public Product? product { get; set; }

	}

	public class CategoryDto
	{
		public int categoryId { get; set; }
		public string? categoryName { get; set; }
	}
}
