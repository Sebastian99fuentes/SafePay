

using AutoMapper;
using MediatR;
using Users.Application.Commands;
using Users.Application.Exceptions;
using Users.Core.Entities;
using Users.Core.Repository;

namespace Users.Application.Handlers
{
    public class UpdateUserQueryHandler : IRequestHandler<UpdateUserCommand, Unit>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UpdateUserQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
            {
                throw new UserNotFoundException(nameof(User), request.Id);
            }
             _mapper.Map(request, user, typeof(UpdateUserCommand), typeof(User));
            await _userRepository.UpdateAsync(user);
            return Unit.Value;
        }
 

    }
}
