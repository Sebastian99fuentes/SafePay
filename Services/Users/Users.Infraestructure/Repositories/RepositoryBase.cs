

using Microsoft.EntityFrameworkCore;
using Users.Core.Common;
using Users.Core.Repository;
using Users.Infraestructure.Data;
/// <summary>
/// Repositorio genérico base para realizar operaciones CRUD asíncronas
/// sobre entidades que hereden de <see cref="EntityBase"/>.
/// </summary>
namespace Users.Infraestructure.Repositories
{
    public class RepositoryBase<T> : IAsyncRepository<T> where T : EntityBase
    {
        protected readonly UserContext _dbcontext;
        public RepositoryBase( UserContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public  async Task<T> AddAsync(T entity)
        {
            _dbcontext.Set<T>().Add(entity);
            await _dbcontext.SaveChangesAsync();
            return entity;
        }

        public async Task<T> DeleteAsync(T entity)
        {
            _dbcontext.Set<T>().Remove(entity);
            await _dbcontext.SaveChangesAsync();
            return entity;
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _dbcontext.Set<T>().FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbcontext.Entry(entity).State = EntityState.Modified;
            await _dbcontext.SaveChangesAsync();
            return entity;
        }
    }
}
