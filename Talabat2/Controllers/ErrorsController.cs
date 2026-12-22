using Microsoft.AspNetCore.Mvc;
using Talabat2.apis.Errors;

namespace Talabat2.apis.Controllers
{
    [Route("errors/{code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorsController : ControllerBase
    {
        public IActionResult Error(int code)
        {
            return new ObjectResult(new ApiErrorResponse(code))
            {
                StatusCode = code
            };
        }
    }
}