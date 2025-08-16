

using MediatR;

namespace Users.Application.Commands
{
    public class DeleteUserCommand : IRequest<Unit>
    {
        public Guid Id { get; set; } 

    }

}
