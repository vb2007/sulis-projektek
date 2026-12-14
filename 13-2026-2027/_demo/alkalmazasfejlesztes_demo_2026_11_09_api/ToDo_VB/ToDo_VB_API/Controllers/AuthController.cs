using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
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

        SymmetricSecurityKey key = new (Encoding.UTF8.GetBytes(_jwtOptions.Key));
        SigningCredentials signingCredentials = new (key, SecurityAlgorithms.HmacSha256);
        Claim[] claims =
            [
                //new Claim() => Claim elhagyható
                new (ClaimTypes.NameIdentifier, user.UserName),
                new (ClaimTypes.Name, user.Name),
                new (ClaimTypes.Email, user.Email),
                new (ClaimTypes.Role, "user")
            ];

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(15),
            signingCredentials: signingCredentials
        );

        string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(tokenString);
    }
}