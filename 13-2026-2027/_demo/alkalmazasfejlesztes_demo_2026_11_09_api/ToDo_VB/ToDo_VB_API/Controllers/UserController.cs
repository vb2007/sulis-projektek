using System.Security.Claims;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDo_VB_API.Model;

namespace ToDo_VB_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    readonly IDataStore _dataStore;
    private readonly IValidator<User> _validator;
    
    public UserController(IDataStore dataStore, IValidator<User> validator)
    {
        _dataStore = dataStore
                     ?? throw new ArgumentNullException(nameof(dataStore));
        
        _validator = validator
                     ?? throw new ArgumentNullException(nameof(validator));
    }
    
    // GET: api/<UserController>
    [HttpGet]
    public IEnumerable<User> Get()
    {
        return ((IItemStore<User>)_dataStore).GetAll();
    }

    // GET api/<UserController>/username
    [HttpGet("{username}")]
    public IActionResult Get(string userName)
    {
        User? user = Get().FirstOrDefault(x => x.UserName == userName);
        return user == null ? NotFound() : Ok();
    }

    // POST api/<UserController>
    [HttpPost]
    public IActionResult Post([FromBody] User value)
    {
        ValidationResult result = _validator.Validate(value);
        
        if (!result.IsValid)
        {
            BadRequest(result);
        }

        _dataStore.Add(value);
        return Ok(value);
    }

    // PUT api/<UserController>/username
    [HttpPut("{username}")]
    [Authorize]
    public IActionResult Put(string username, [FromBody] User value)
    {
        ClaimsIdentity? identity = HttpContext.User.Identities as ClaimsIdentity;

        if (identity == null)
        {
            return BadRequest("Something went wrong.");
        }

        string identityUser = identity.Claims
            .FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)! //auth controllerben elmentve
            .Value;
        
        if (username != identityUser)
        {
            bool isAdmin = identity.Claims
                .Where(x => x.Type == ClaimTypes.Role)
                .Where(_ => true) // avagy x => x.Value != null
                .Any(x => x.Value! == "Administrator");

            if (!isAdmin)
            {
                return BadRequest("May not change someone else's user.");
            }
            
            return BadRequest("May not change username.");
        }
        
        ValidationResult result = _validator.Validate(value);

        if (!result.IsValid)
        {
            return BadRequest(result);
        }

        value.UserName = username;

        if (!_dataStore.Update(value))
        {
            return NotFound();
        }

        return Ok(value);
    }

    // DELETE api/<UserController>/username
    [HttpDelete("{username}")]
    // [Authorize(Roles = "Administrator")]
    // [Authorize(Roles = "Administrator, User")]
    public IActionResult Delete(string username)
    {
        User? user = Get().FirstOrDefault(x => x.UserName == username);

        if (user == null)
        {
            return NotFound();
        }

        _dataStore.Delete(user);

        return NoContent();
    }
}