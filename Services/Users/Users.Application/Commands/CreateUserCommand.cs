

using MediatR;
using Users.Core.Entities;

namespace Users.Application.Commands
{
    public class CreateUserCommand : IRequest<User>
    {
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
