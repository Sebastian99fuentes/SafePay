

using MediatR;

namespace Users.Application.Querys
{
    public class GetCedulaQuery : IRequest<bool>
    {
        public string? Cedula { get; set; }
        public GetCedulaQuery(string? cedula)
        {
            Cedula = cedula;
        }
    }
}
