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

//Configuracion de Autenticacion JWT
builder.Services.AddJwtAuthentication(builder.Configuration);

// Registrar capas de Application e Infrastructure
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

//Configurar Scalar para entorno de desarrollo
app.UseScalarDocumentation();

//Activacion politica de corss
app.UseCors(
    PolicyCorssList.WhiteList.ToString()
);

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
