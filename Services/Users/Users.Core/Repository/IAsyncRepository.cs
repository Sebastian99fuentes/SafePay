
using Users.Core.Common;

/// <summary>
/// define un contrato genérico para operaciones de acceso a datos (CRUD) 
/// de manera asíncrona sobre cualquier entidad que herede de EntityBase.
/// </summary>
/// 

namespace Users.Core.Repository
{
    public interface IAsyncRepository<T> where T : EntityBase
    {
        Task<T?> GetByIdAsync (Guid id);

        Task<T> UpdateAsync(T entity);

        Task<T> AddAsync(T entity);

        Task<T> DeleteAsync(T entity);
    }
}
