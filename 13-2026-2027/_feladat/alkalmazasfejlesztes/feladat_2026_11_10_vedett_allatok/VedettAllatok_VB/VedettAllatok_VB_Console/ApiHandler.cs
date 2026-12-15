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
    public record AnimalListResponse(List<AnimalResponse> Animals);

    public async Task<AnimalListResponse?> HighestValuedAnimals(string path)
    {
        AnimalListResponse? animalListResponse = null;

        HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync($"animals");
        if (httpResponseMessage.IsSuccessStatusCode)
        {
            string content = await httpResponseMessage.Content.ReadAsStringAsync();
            animalListResponse = JsonSerializer.Deserialize<AnimalListResponse>(content);
            
        }

        return animalListResponse;
    }
}