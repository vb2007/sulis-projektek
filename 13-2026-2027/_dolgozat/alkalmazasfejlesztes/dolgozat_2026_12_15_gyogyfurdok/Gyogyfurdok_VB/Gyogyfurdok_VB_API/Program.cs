namespace Gyogyfurdok_VB_API;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        WebApplication app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(x => x.SwaggerEndpoint("/openapi/v1.json", "Gyógyfürdők API v1"));
        }

        app.UseAuthorization();

        //app.UseHttpsRedirection();

        app.MapControllers();

        app.Run();
    }
}
