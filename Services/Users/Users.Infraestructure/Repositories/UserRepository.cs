

using Microsoft.EntityFrameworkCore;
using Users.Core.Entities;
using Users.Core.Repository;
using Users.Infraestructure.Data;
/// <summary>
/// Repositorio especializado para la entidad <see cref="User"/>.
/// Hereda operaciones CRUD de <see cref="RepositoryBase{User}"/> y agrega métodos específicos.
/// </summary>
namespace Users.Infraestructure.Repositories
{
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        public UserRepository(UserContext dbContext) : base(dbContext)
        {
            
        }
        public async Task<User?> GetUserProfile(string ID)
        {
            var profile = await _dbcontext.Users
                .Where(u => u.Cedula == ID)
                .FirstOrDefaultAsync();
            return profile;

        }

        public async Task<bool> UserExists(string cedula)
        {
           return await  _dbcontext.Users.AnyAsync(u => u.Cedula == cedula);
        }
    }
}
