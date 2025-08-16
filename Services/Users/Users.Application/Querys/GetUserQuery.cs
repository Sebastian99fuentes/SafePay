

using MediatR;
using Users.Application.Responses;

namespace Users.Application.Querys
{
    public class GetUserQuery : IRequest<UserResponse>
    {
        public string ID { get; set; }

        public GetUserQuery(string id)
        {
            ID = id;
        }
    }
}
