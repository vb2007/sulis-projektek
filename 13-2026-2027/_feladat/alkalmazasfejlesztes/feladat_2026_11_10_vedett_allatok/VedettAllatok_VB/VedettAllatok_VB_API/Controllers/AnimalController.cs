using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VedettAllatok_VB_API.Model;

namespace VedettAllatok_VB_API.Controllers;

[Route("api/")]
[ApiController]
public class AnimalController : ControllerBase
{
    private readonly IDataStore _dataStore;

    public AnimalController(IDataStore dataStore)
    {
        _dataStore = dataStore
                     ?? throw new ArgumentNullException(nameof(dataStore));
    }
    
    [HttpGet("animals")]
    public IEnumerable<Animal> Get()
    {
        return _dataStore.GetAll();
    }
    
    [HttpGet("animalsById/{id}")]
    public IActionResult Get(int id)
    {
        Animal? animal = Get().FirstOrDefault(x => x.Id == id);
        return animal == null ? NotFound() : Ok(animal);
    }

    [HttpGet("animalsByYear/{year}")]
    public IActionResult GetByYear(int year)
    {
        IEnumerable<Animal> animals = Get().Where(x => x.Year == year);

        if (!animals.Any())
        {
            return NotFound("No animals recorded in that year.");
        }
        
        return Ok(animals);
    }

    [HttpGet("categories")]
    public IActionResult GetCategories()
    {
        IEnumerable<string> categories = Get()
            .Select(x => x.Category)
            .Distinct()
            .OrderBy(x => x);

        if (!categories.Any())
        {
            return NotFound("No categories recorded.");
        }
        
        return Ok(categories);
    }

    [HttpGet("animalsByCategory/{category}")]
    public IActionResult AnimalsByCategory(string category)
    {
        IEnumerable<Animal> animals = Get().Where(x => x.Category == category);

        if (!animals.Any())
        {
            return NotFound("No animals recorded with such category");
        }

        return Ok(animals);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Animal value)
    {
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] Animal value)
    {
        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok();
    }
}
