using System.Net.Http.Headers;
using System.Text.Json;

namespace Gyogyfurdok_VB_Console;

public class ApiHandler
{
    private readonly HttpClient _httpClient;

    public ApiHandler(string baseUrl)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };

        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public record GyogyfurdoResponse(int id, string nev, string telepules, int irsz, string megye);

    private async Task<List<GyogyfurdoResponse>?> GetGyogyfurdok(string path)
    {
        HttpResponseMessage response = await _httpClient.GetAsync(path);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        string content = await response.Content.ReadAsStringAsync();
        List<GyogyfurdoResponse> gyogyfurdok = JsonSerializer.Deserialize<List<GyogyfurdoResponse>>(content) ?? [];

        return gyogyfurdok.Count == 0 ? null : gyogyfurdok;
    }

    public async Task<int> GyogyfurdokSzama(string telepules)
    {
        List<GyogyfurdoResponse>? gyogyfurdok = await GetGyogyfurdok("Furdo");

        if (gyogyfurdok != null)
        {
            return gyogyfurdok.Where(x => x.telepules == "Budapest").Count();
        }

        return 0;
    }

    public async Task<Dictionary<string, int>?> TelepulesenkentiSzam()
    {
        List<GyogyfurdoResponse>? gyogyfurdok = await GetGyogyfurdok("Furdo");

        if (gyogyfurdok == null)
        {
            return null;
        }

        return gyogyfurdok!
            .GroupBy(x => x.telepules)
            .Where(x => x.Count() >= 2)
            .ToDictionary(x => x.Key, x => x.Count());
    }

    public async Task<GyogyfurdoResponse?> GyogyfurdoByid(int id)
    {
        HttpResponseMessage response = await _httpClient.GetAsync($"Furdo/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        string content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<GyogyfurdoResponse>(content);
    }

    //public async Task<List<GyogyfurdoResponse>?> GetGyogyfurdokByTelepules()
    //{
    //    List<GyogyfurdoResponse>? gyogyfurdok = await GetGyogyfurdok("Furdo");

    //    if (gyogyfurdok != null)
    //    {
    //        return gyogyfurdok.Distinct(x => x.telepules);
    //    }
    //}
}
