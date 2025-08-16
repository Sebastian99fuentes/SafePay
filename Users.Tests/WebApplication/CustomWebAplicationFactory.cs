using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Users.Infraestructure.Data;
namespace Users.Tests.WebApplication
{
    public class CustomWebAplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Test"); // Environment Test

            builder.ConfigureTestServices(services =>
            {

                // Aquí no hacemos InMemory ni eliminamos registros
                // EF Core usará la cadena de conexión de appsettings.Test.json
                // Se pueden aplicar migraciones si quieres
                using var scope = services.BuildServiceProvider().CreateScope();
                services.AddDbContext<UserContext>(options =>
                {
                    options.UseSqlServer("Server=localhost,1435;Database=OrderingDb_Test;User Id=SA;Password=StrongP@ss123;TrustServerCertificate=True;");
                });
            });


        }
    }
}

