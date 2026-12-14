using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ToDo_VB_API.Model;

namespace ToDo_VB_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    readonly IDataStore _dataStore;
    
    public AuthController(IDataStore dataStore)
    {
        _dataStore = dataStore
                     ?? throw new ArgumentNullException(nameof(dataStore));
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