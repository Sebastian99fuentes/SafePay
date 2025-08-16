using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Users.Application.Commands;
using Users.Application.Handlers;
using Users.Application.Querys;
using Users.Application.Responses;

namespace Users.API.Controllers
{
    public class UserController : ApiController
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("userCi", Name = "GetUserByCi")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserByCI(string Id)
        {
            var query = new GetUserQuery(Id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost(Name ="CreateUser")]
        [ProducesResponseType((int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand userResponse)
        {
            var query = new GetCedulaQuery(userResponse.Cedula);
            var exists = await _mediator.Send(query);
            if (exists == true)
            {
                return Conflict($"Ya existe un usuario con la cédula {userResponse.Cedula}");
            }

            var result =  await _mediator.Send(userResponse);
            return CreatedAtAction(nameof(GetUserByCI), new { Id = result.Id }, result);

        }

        [HttpPut(Name = "UpdateUser")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommand userResponse)
        {
            var result = await _mediator.Send(userResponse);
           
            return NoContent(); // Return appropriate response after update
        }


        [HttpDelete("{id}", Name = "DeleteUser")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var command = new DeleteUserCommand() { Id = id};
            await _mediator.Send(command);
            return NoContent(); // Return appropriate response after deletion
        }
    }
}
