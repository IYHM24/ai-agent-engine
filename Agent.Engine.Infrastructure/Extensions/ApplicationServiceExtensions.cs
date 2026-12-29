// Agent.Engine.Application/Extensions/ApplicationServiceExtensions.cs
using Agent.Engine.Application.Options;
using Agent.Engine.Infrastructure.Extensions.Registration;
using Microsoft.Extensions.DependencyInjection;

namespace Agent.Engine.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        //Options
        services.AddOptions<AgentChatOptions>()
            .BindConfiguration(AgentChatOptions.SectionName)
            .ValidateOnStart();

        // Use cases - Chat
        services.AddChatUseCases();

        // Use cases - Usuarios 
        services.AddAuthUseCases();

        return services;
    }
}
