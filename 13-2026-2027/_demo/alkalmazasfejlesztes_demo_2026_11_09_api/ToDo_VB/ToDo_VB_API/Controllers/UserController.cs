using FluentValidation;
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
        //this. elhagyhatő _dataStore és _validator elől
        
        _dataStore = dataStore
                     ?? throw new ArgumentNullException(nameof(dataStore));
        
        _validator = validator
                     ?? throw new ArgumentNullException(nameof(validator));
    }
    
    // GET: api/<ValuesController>
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return new string[] { "value1", "value2" };
    }

    // GET api/<ValuesController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
        return "value";
    }

    // POST api/<ValuesController>
    [HttpPost]
    public void Post([FromBody] string value)
    {
    }

    // PUT api/<ValuesController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<ValuesController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
}