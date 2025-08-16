
using Users.Core.Entities;

/// <summary>
/// Metodo para obtener el perfil del usuario GetUserProfile.
/// </summary>
/// 
namespace Users.Core.Repository
{
    public interface IUserRepository : IAsyncRepository<User>
    {
        Task<User?> GetUserProfile(string Id);
        Task<bool> UserExists(string cedula);
    }
}
