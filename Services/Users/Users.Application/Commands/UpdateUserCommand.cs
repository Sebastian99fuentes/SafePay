

using MediatR;

namespace Users.Application.Commands
{
    public class UpdateUserCommand : IRequest<Unit>
    {
        public Guid Id { get; set; }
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
