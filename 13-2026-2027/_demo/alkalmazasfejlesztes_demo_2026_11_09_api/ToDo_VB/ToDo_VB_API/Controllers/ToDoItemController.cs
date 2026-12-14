using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDo_VB_API.Model;

namespace ToDo_VB_API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ToDoItemController : ControllerBase
{
    readonly IDataStore _dataStore;
    private readonly IValidator<ToDoItem> _validator;
    
    public ToDoItemController(IDataStore dataStore, IValidator<ToDoItem> validator)
    {
        //this. elhagyhatő _dataStore és _validator elől
        
        _dataStore = dataStore
            ?? throw new ArgumentNullException(nameof(dataStore));
        
        _validator = validator
            ?? throw new ArgumentNullException(nameof(validator));
    }

    // GET: api/<ToDoItemController>
    [HttpGet]
    [AllowAnonymous]
    public IEnumerable<ToDoItem> Get()
    {
        return ((IItemStore<ToDoItem>)_dataStore).GetAll();
    }

    // GET api/<ToDoItemController>/5
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        ToDoItem? item = Get().FirstOrDefault(x => x.Id == id);
        return item == null ? NotFound() : Ok(item);
    }

    // POST api/<ToDoItemController>
    [HttpPost]
    public IActionResult Post([FromBody] ToDoItem value)
    {
        ValidationResult result = _validator.Validate(value);

        if (!result.IsValid)
        {
            return BadRequest(result);
        }
        
        int newId = 1;
        try
        {
            newId = Get().Max(x => x.Id) + 1;
        }
        catch
        {
            // return BadRequest("Invalid value.");
        }

        value.Id = newId;
        _dataStore.Add(value);

        return Ok(value);
    }

    // PUT api/<ToDoItemController>/5
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] ToDoItem value)
    {
        ValidationResult result = _validator.Validate(value);

        if (!result.IsValid)
        {
            return BadRequest(result);
        }
        
        value.Id = id;
        
        if (!_dataStore.Update(value))
        {
            return NotFound();
        }

        return Ok(value);
    }

    // DELETE api/<ToDoItemController>/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        ToDoItem? item = Get().FirstOrDefault(x => x.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        _dataStore.Delete(item);
        return Ok(item);
    }
}
