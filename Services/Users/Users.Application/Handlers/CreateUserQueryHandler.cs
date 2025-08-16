

using AutoMapper;
using MediatR;
using Users.Application.Commands;
using Users.Core.Entities;
using Users.Core.Repository;

namespace Users.Application.Handlers
{
    public class CreateUserQueryHandler : IRequestHandler<CreateUserCommand, User>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public CreateUserQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<User> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var  user = _mapper.Map<User>(request);
            await _userRepository.AddAsync(user);

            return user; // Return the created user or any other appropriate response
        }
    }
}
