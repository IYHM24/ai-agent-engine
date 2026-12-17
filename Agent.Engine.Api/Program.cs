using Agent.Engine.Api.Extensions;
using Agent.Engine.Application.Extensions;
using Agent.Engine.Infrastructure.Extensions;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

//Controladores y Open Api
builder.Services.AddControllers();
builder.Services.AddOpenApi();

//Configuracion de CORSS
builder.Services.AddCorssConfiguration(builder.Configuration);

// Registrar capas de Application e Infrastructure (incluye Semantic Kernel + Ollama)
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

//Configurar Scalar para entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    // Genera el documento JSON de la API en /openapi/v1.json
    app.MapOpenApi();

    // Expone la interfaz gráfica de Scalar
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle(
                (builder.Configuration["AppProperties:Name"] ?? "App") 
                + " - Documentation"
            )
            .WithTheme(ScalarTheme.Purple) // Temas: Purple, Mars, DeepSpace, BluePlanet, Satyr, etc.
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

//Activacion politica de corss
app.UseCors(
    PolicyCorssList.WhiteList.ToString()
);

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
