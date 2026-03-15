using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DataAccessApp.Application.Interfaces;
using DataAccessApp.Application.Models;
using System.Security.Claims;

namespace DataAccessApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/execute")]
    public class ExecuteController : ControllerBase
    {
        private readonly IStoredProcedureExecutor _executor;

        public ExecuteController(IStoredProcedureExecutor executor)
        {
            _executor = executor;   
        }

        [HttpPost]
        public async Task<IActionResult> Execute(
            [FromHeader(Name = "X-Procedure-Name")] string procedureName,
            [FromBody] ExecuteRequest request)
        {
            var clientId = User.FindFirst("clientId")?.Value;

            if (string.IsNullOrEmpty(clientId)) {
                return Unauthorized();
            }

            var result = await _executor.ExecuteAsync(procedureName, clientId, request.Parameters);

            return Ok(result);

        }
    }
}
