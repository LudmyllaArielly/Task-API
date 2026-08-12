using Microsoft.AspNetCore.Mvc;
using Task.Application.UseCases.Task.Register;
using Task.Communication.Requests;

namespace Task.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(RequestTaskJson), StatusCodes.Status201Created)]
        public IActionResult Register([FromBody] RequestTaskJson request) 
        {
            var useCase = new RegisterTaskUseCase();

            var response = useCase.Execute(request);

            return Created(string.Empty, response);
        }
    }
}
