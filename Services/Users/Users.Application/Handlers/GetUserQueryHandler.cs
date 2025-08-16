using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Application.Querys;
using Users.Application.Responses;
using Users.Core.Repository;

namespace Users.Application.Handlers
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserQueryHandler(IUserRepository _UserRepository, IMapper mapper)
        {
            _userRepository = _UserRepository;
            _mapper = mapper;
        }
        public async Task<UserResponse> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
           var user = await _userRepository.GetUserProfile(request.ID);
            return  _mapper.Map<UserResponse>(user);
        }
    }
}
