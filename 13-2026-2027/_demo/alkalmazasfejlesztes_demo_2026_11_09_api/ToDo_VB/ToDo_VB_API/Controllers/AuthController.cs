using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ToDo_VB_API.Model;
using ToDo_VB_API.Options;

namespace ToDo_VB_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    readonly IDataStore _dataStore;
    private readonly JwtOptions _jwtOptions;
    
    public AuthController(IDataStore dataStore, IOptions<JwtOptions> jwtOptions)
    {
        _dataStore = dataStore
                     ?? throw new ArgumentNullException(nameof(dataStore));

        _jwtOptions = jwtOptions.Value;
    }
    
    // POST api/<AuthController>
    [HttpPost]
    public IActionResult Post([FromBody] AuthUser value)
    {
        User? user = ((IItemStore<User>)_dataStore)
            .GetAll()
            .FirstOrDefault(x => x.UserName == value.Username);

        if (user == null)
        {
            return BadRequest("Invalid username or password.");
        }

        if (!user.Matches(value.Password))
        {
            return BadRequest("Invalid username or password.");
        }
    }
}