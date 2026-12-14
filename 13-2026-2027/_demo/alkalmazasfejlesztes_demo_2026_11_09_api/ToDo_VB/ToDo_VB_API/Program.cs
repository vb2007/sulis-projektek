using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using MsOptions = Microsoft.Extensions.Options.Options;
using Microsoft.IdentityModel.Tokens;
using ToDo_VB_API.Model;
using ToDo_VB_API.Options;
using ToDo_VB_API.Validators;

namespace ToDo_VB_API;

public abstract class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        JwtOptions jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;
        // ez kell a jwt-hez az AuthController IOptions<JwtOptions> miatt. nem tudom miért, de nélküle crashel
        builder.Services.AddSingleton(MsOptions.Create(jwt));
        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
                };
            });
        
        builder.Services.AddControllers();
        builder.Services.AddSingleton<IDataStore, DataStore>(); //saját modellek használata
        builder.Services.AddValidatorsFromAssemblyContaining<ToDoItemValidator>(); //validálás
        builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();
        
        // Új .NET és swagger verziókban kell a validáláshoz (int | string) hogy a swagger engedje elküldeni a requestet
        builder.Services.ConfigureHttpJsonOptions(x => x.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
        builder.Services.AddOpenApi();
        // builder.Services.AddEndpointsApiExplorer();

        WebApplication app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(x => x.SwaggerEndpoint("/openapi/v1.json", "API v1"));
        }

        app.UseHttpsRedirection();
        
        app.UseAuthorization();
        app.UseAuthentication();
        
        app.MapControllers();
        
        app.Run();
    }
}
