

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Options;

/// <summary>
/// Factoría para crear instancias de <see cref="UserContext"/> en tiempo de diseño,
/// necesaria para ejecutar migraciones y otras tareas de EF Core sin iniciar la aplicación.
/// </summary>
/// 
namespace Users.Infraestructure.Data
{
    public class UserFactory : IDesignTimeDbContextFactory<UserContext>
    {
        public UserContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UserContext>();
            optionsBuilder.UseSqlServer("Data Source=userdb");
            return new UserContext(optionsBuilder.Options);
        }
    }
}
