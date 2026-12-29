// Agent.Engine.Application/Extensions/ApplicationServiceExtensions.cs
using Agent.Engine.Application.UseCases.Chat.SendMessage;
using Microsoft.Extensions.DependencyInjection;
using Agent.Engine.Application.Options;

namespace Agent.Engine.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        //Options
        services.AddOptions<AgentChatOptions>()
            .BindConfiguration(AgentChatOptions.SectionName)
            .ValidateOnStart();

        services.AddScoped<ChatStreamHandler>();

        // Aquí irán tus futuros Use Cases / Event Handlers
        return services;
    }
}
