using System.Text.Json.Serialization;
using FluentValidation;
using ToDo_VB_API.Model;
using ToDo_VB_API.Validators;

namespace ToDo_VB_API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddSingleton<IDataStore, DataStore>();
        builder.Services.AddValidatorsFromAssemblyContaining<ToDoItemValidator>();
        
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        
        // Új .NET és swagger verziókban kell a validáláshoz (int | string) hogy a swagger engedje elküldeni a requestet
        builder.Services.ConfigureHttpJsonOptions(x => x.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
        builder.Services.AddOpenApi();
        // builder.Services.AddEndpointsApiExplorer();

        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(x => x.SwaggerEndpoint("/openapi/v1.json", "API v1"));
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
