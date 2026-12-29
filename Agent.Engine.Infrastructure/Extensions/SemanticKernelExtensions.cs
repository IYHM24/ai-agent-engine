// Agent.Engine.Infrastructure/Extensions/SemanticKernelExtensions.cs
using Agent.Engine.Infrastructure.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace Agent.Engine.Infrastructure.Extensions;

public static class SemanticKernelExtensions
{
    /// <summary>
    /// Configuracion Ollama Semantic Kernel
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddOllamaSemanticKernel(
        this IServiceCollection services,
        AgentAiOptions agentAiOptions)
    {
        var modelId = agentAiOptions.ModelId ?? "qwen2.5:7b";
        var endpoint = agentAiOptions.Endpoint ?? "http://localhost:11434";

        var kernelBuilder = services.AddKernel();

        kernelBuilder.AddOllamaChatCompletion(
            modelId: modelId,
            endpoint: new Uri(endpoint));

        // Plugins futuros: sí podrán inyectar servicios del DI principal
        // kernelBuilder.Plugins.AddFromType<MiPlugin>();

        return services;
    }
}