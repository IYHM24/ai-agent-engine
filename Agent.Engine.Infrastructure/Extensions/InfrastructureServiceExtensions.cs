// Agent.Engine.Infrastructure/Extensions/InfrastructureServiceExtensions.cs
using Agent.Engine.Application.Ports;
using Agent.Engine.Domain.Repositories;
using Agent.Engine.Infrastructure.AI;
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
        // Reutiliza tu extensión actual sin tocarla
        services.AddOllamaSemanticKernel(configuration);

        // IA / Streaming
        services.AddScoped<IAgentStreamer, SemanticKernelAgentStreamer>();

        // Persistencia (Singleton mientras sea en memoria)
        services.AddSingleton<IUserSessionRepository, InMemoryUserSessionRepository>();

        return services;
    }
}