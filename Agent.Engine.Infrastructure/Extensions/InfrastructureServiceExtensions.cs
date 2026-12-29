// Agent.Engine.Infrastructure/Extensions/InfrastructureServiceExtensions.cs
using Agent.Engine.Application.Ports;
using Agent.Engine.Domain.Repositories;
using Agent.Engine.Infrastructure.AI;
using Agent.Engine.Infrastructure.Extensions.Options;
using Agent.Engine.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Agent.Engine.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {

        //Options
        services
            .AddOptions<AgentAiOptions>()
            .BindConfiguration(AgentAiOptions.SectionName)
            .ValidateOnStart();

        //Options - Nivel Kernel
        var agentAiOptions = configuration.
            GetSection(AgentAiOptions.SectionName).
            Get<AgentAiOptions>() ?? throw new InvalidOperationException(
                $"No se pudo cargar la configuración de {AgentAiOptions.SectionName}."
            );

        // Servicios de Infraestructura
        services
            // Reutiliza tu extensión actual sin tocarla
            .AddOllamaSemanticKernel(agentAiOptions)

            // IA / Streaming
            .AddScoped<IAgentStreamer, SemanticKernelAgentStreamer>()

            // Persistencia (Singleton mientras sea en memoria)
            .AddSingleton<IUserSessionRepository, InMemoryUserSessionRepository>();

        return services;
    }
}