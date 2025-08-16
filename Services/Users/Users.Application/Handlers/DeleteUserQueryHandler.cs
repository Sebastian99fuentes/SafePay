

using MediatR;
using Users.Application.Commands;
using Users.Core.Repository;

namespace Users.Application.Handlers
{
    public class DeleteUserQueryHandler : IRequestHandler<DeleteUserCommand, Unit>
    {
        public readonly IUserRepository _userRepository;
        public DeleteUserQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
           var userDelete = await _userRepository.GetByIdAsync(request.Id);
            if(userDelete == null)
            {
                throw new Exception("El usuario no existe");
            }
            await _userRepository.DeleteAsync(userDelete); 
            return Unit.Value;
        }
    }
}
