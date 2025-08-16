using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Application.Querys;
using Users.Core.Repository;

namespace Users.Application.Handlers
{
    public class GetCedulaQueryHandler : IRequestHandler<GetCedulaQuery, bool>
    {
        private readonly IUserRepository _userRepository;
        public GetCedulaQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(GetCedulaQuery request, CancellationToken cancellationToken)
        {

            return await _userRepository.UserExists(request.Cedula);
        }
    }
}
