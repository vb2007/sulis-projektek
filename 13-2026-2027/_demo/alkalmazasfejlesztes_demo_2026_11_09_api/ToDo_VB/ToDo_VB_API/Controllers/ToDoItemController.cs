using Microsoft.AspNetCore.Mvc;
using ToDo_VB_API.Model;

namespace ToDo_VB_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ToDoItemController : ControllerBase
{
    IDataStore dataStore;
    public ToDoItemController(IDataStore dataStore)
    {
        this.dataStore = dataStore
            ?? throw new ArgumentNullException(nameof(dataStore));
    }


    // GET: api/<ToDoItemController>
    [HttpGet]
    public IEnumerable<ToDoItem> Get()
    {
        return new string[] { "value1", "value2" };
    }

    // GET api/<ToDoItemController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
        return "value";
    }

    // POST api/<ToDoItemController>
    [HttpPost]
    public void Post([FromBody] string value)
    {
    }

    // PUT api/<ToDoItemController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<ToDoItemController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
}
