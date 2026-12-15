using Gyogyfurdok_VB_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gyogyfurdok_VB_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FurdoController : ControllerBase
{
    private readonly IDataStore _dataStore;

    public FurdoController(IDataStore dataStore)
    {
        _dataStore = dataStore
            ?? throw new ArgumentNullException(nameof(dataStore));
    }

    [HttpGet]
    public IEnumerable<Gyogyfurdo> Get()
    {
        return _dataStore.GetAll();
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        Gyogyfurdo? gyogyfurdo = Get().FirstOrDefault(x => x.Id == id);

        if (gyogyfurdo == null)
        {
            return NotFound();
        }
        
        return Ok(gyogyfurdo);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Gyogyfurdo value)
    {
        value.Id = Get().Max(x => x.Id) + 1;
        _dataStore.Add(value);

        return Ok(value);
    }
}
