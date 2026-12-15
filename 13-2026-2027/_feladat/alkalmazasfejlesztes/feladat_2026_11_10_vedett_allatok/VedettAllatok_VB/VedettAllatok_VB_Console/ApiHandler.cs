using System.Net.Http.Headers;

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
}