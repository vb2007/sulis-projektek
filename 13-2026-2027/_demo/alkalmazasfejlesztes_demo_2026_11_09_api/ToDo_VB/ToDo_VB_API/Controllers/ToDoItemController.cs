using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ToDo_VB_API.Model;

namespace ToDo_VB_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ToDoItemController : ControllerBase
{
    readonly IDataStore dataStore;
    private readonly IValidator<ToDoItem> validator;
    
    public ToDoItemController(IDataStore dataStore, IValidator<ToDoItem> validator)
    {
        this.dataStore = dataStore
            ?? throw new ArgumentNullException(nameof(dataStore));
        
        this.validator = validator
            ?? throw new ArgumentNullException(nameof(validator));
    }

    // GET: api/<ToDoItemController>
    [HttpGet]
    public IEnumerable<ToDoItem> Get()
    {
        return ((IItemStore<ToDoItem>)dataStore).GetAll();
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
        var result = validator.Validate(value);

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
        dataStore.Add(value);

        return Ok(value);
    }

    // PUT api/<ToDoItemController>/5
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] ToDoItem value)
    {
        var result = validator.Validate(value);

        if (!result.IsValid)
        {
            return BadRequest(result);
        }
        
        value.Id = id;
        
        if (!dataStore.Update(value))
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

        dataStore.Delete(item);
        return Ok(item);
    }
}
