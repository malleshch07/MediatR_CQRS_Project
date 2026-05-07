using MediatR;
using MediatR_CQRS_Project.Command;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MediatR_CQRS_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        
        private readonly IMediator _mediator;


        public UserController(IMediator mediator)
        {

            _mediator = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserCommand cuc)
        {
            var result = await _mediator.Send(cuc);

            return Ok(result);
        }
            
    }
}
