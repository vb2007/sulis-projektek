using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDo_VB_API.Model;

namespace ToDo_VB_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    // POST api/<AuthController>
    [HttpPost]
    public void Post([FromBody] AuthUser value)
    {
        
    }
}