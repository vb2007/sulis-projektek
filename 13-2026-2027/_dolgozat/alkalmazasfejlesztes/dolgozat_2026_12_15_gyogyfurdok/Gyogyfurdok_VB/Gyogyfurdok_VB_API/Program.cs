using Gyogyfurdok_VB_API.Models;
using System.Text.Json.Serialization;

namespace Gyogyfurdok_VB_API;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        builder.Services.ConfigureHttpJsonOptions(x => x.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
        builder.Services.AddOpenApi();

        //beolvasás
        DataStore dataStore = new ();
        string csvPath = Path.Combine(AppContext.BaseDirectory, "Sources", "gyogyfurdok.csv");
        dataStore.LoadFromFile(File.ReadAllLines(csvPath).Skip(1));

        builder.Services.AddSingleton<IDataStore>(dataStore);

        WebApplication app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(x => x.SwaggerEndpoint("/openapi/v1.json", "Gyógyfürdők API v1"));
        }

        app.UseAuthorization();

        app.UseHttpsRedirection();

        app.MapControllers();

        app.Run();
    }
}
