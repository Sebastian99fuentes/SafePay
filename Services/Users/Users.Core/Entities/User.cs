
using Users.Core.Common;

namespace Users.Core.Entities
{
    /// <summary>
    /// Representa un usuario del sistema.
    /// </summary>
    /// 
    public class User : EntityBase
    {
        public User()
        {
            Id = Guid.NewGuid();
        }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Cedula { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }

        public string? Provincia { get; set; }
        public DateTime? DataNascimento { get; set; }
        public bool Activo { get; set; }

    }

}
