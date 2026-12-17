// Agent.Engine.Application/Extensions/ApplicationServiceExtensions.cs
using Agent.Engine.Application.UseCases.Chat.SendMessage;
using Microsoft.Extensions.DependencyInjection;

namespace Agent.Engine.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ChatStreamHandler>();

        // Aquí irán tus futuros Use Cases / Event Handlers
        return services;
    }
}