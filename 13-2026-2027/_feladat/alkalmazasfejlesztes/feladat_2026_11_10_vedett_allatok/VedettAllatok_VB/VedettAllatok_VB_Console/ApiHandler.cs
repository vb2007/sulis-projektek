using System.Net.Http.Headers;
using System.Text.Json;

namespace VedettAllatok_VB_Console;

public class ApiHandler
{
    private readonly HttpClient _httpClient;

    public ApiHandler(string baseUrl)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };

        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public record AnimalResponse(int id, string name, string value, int year, string category);

    public async Task<List<AnimalResponse>?> HighestValuedAnimals()
    {
        HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync("animals");

        if (!httpResponseMessage.IsSuccessStatusCode)
        {
            return null;
        }

        string content = await httpResponseMessage.Content.ReadAsStringAsync();
        List<AnimalResponse> animals = JsonSerializer.Deserialize<List<AnimalResponse>>(content) ?? [];
        if (animals.Count == 0)
        {
            return null;
        }

        int highestValue = animals.Max(x => int.Parse(x.value));
        return animals.Where(x => int.Parse(x.value) == highestValue).ToList();
    }

    public async Task<AnimalResponse?> AnimalById(int id)
    {
        HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync($"animalsById/{id}");
        
        if (!httpResponseMessage.IsSuccessStatusCode)
        {
            return null;
        }
        
        string content = await httpResponseMessage.Content.ReadAsStringAsync();
        AnimalResponse animal = JsonSerializer.Deserialize<AnimalResponse>(content)!;
        
        return animal;
    }

    public async Task<List<AnimalResponse>?> AnimalsProtectedInYear(int year)
    {
        return await GetAnimals($"animalsByYear/{year}");
    }

    public async Task<List<AnimalResponse>?> AnimalsByCategory(string category)
    {
        return await GetAnimals($"animalsByCategory/{category}");
    }

    private async Task<List<AnimalResponse>?> GetAnimals(string path)
    {
        HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync(path);

        if (!httpResponseMessage.IsSuccessStatusCode)
        {
            return null;
        }
        
        string content = await httpResponseMessage.Content.ReadAsStringAsync();
        List<AnimalResponse> animals = JsonSerializer.Deserialize<List<AnimalResponse>>(content) ?? [];
        if (animals.Count == 0)
        {
            return null;
        }

        return animals;
    }

    public async Task<List<string>?> GetCategories()
    {
        HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync($"categories");
        
        if (!httpResponseMessage.IsSuccessStatusCode)
        {
            return null;
        }
        
        string content = await httpResponseMessage.Content.ReadAsStringAsync();
        List<string> categories = JsonSerializer.Deserialize<List<string>>(content) ?? [];
        
        if (categories.Count == 0)
        {
            return null;
        }

        return categories;
    }
}