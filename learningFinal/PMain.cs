using learningFinal.Application.IRepository;
using learningFinal.Application.UnitofWork;
using learningFinal.Infrastructure.Data;
using learningFinal.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;


namespace learningFinal
{
	public static class PMain
	{
		public static  IServiceCollection ExtraConfig(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddScoped(typeof(IRepositorys<>), typeof(Repository<>));
			services.AddScoped<IUnitofWork, UnitofWork>();
			services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
			return services;
		} 

	}
}
