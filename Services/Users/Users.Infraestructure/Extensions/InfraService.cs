using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Users.Core.Repository;
using Users.Infraestructure.Data;
using Users.Infraestructure.Repositories;

//: Encapsula toda la configuración de infraestructura en el módulo de infraestructura, 
//    evitando que Program.cs dependa de demasiados detalles internos.
namespace Users.Infraestructure.Extensions
{
    public static class InfraService
    {
        public static IServiceCollection AddInfraService(this IServiceCollection services,IConfiguration configuration
           )
        {
           
         services.AddDbContext<UserContext>(options =>
         options.UseSqlServer(configuration.GetConnectionString("OrderingConnectionString")));
            // Register repositories
            services.AddScoped(typeof(IAsyncRepository<>), typeof(RepositoryBase<>));
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}