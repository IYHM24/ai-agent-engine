using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Scalar.AspNetCore;

namespace Agent.Engine.Api.Extensions;

public static class ScalarExtension
{
    /// <summary>
    /// Habilitar docuemntacion de escalar (solo desarollo)
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static WebApplication UseScalarDocumentation(
        this WebApplication app
    )
    {
        if (!app.Environment.IsDevelopment())
        {
            return app;
        }

        app.MapOpenApi();

        app.MapScalarApiReference(options =>
        {
            var appName = app.Configuration["AppProperties:Name"] ?? "App";

            options
                .WithTitle($"{appName} - Documentation")
                .WithTheme(ScalarTheme.Purple)
                .WithDefaultHttpClient(
                    ScalarTarget.CSharp,
                    ScalarClient.HttpClient);
        });

        return app;
    }
}