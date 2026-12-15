using System.Text.Json.Serialization;
using VedettAllatok_VB_API.Model;

namespace VedettAllatok_VB_API;

public abstract class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        
        builder.Services.ConfigureHttpJsonOptions(x => x.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
        builder.Services.AddOpenApi();

        //data reading
        DataStore dataStore = new();
        dataStore.LoadDataFromFile(File.ReadAllLines("Source/vedett.csv").Skip(1));
        builder.Services.AddSingleton<IDataStore>(dataStore);
        
        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(x => x.SwaggerEndpoint("/openapi/v1.json", "Védett Állatok API v1"));
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();
        
        app.Run();
    }
}