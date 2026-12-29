using Agent.Engine.Application.UseCases.Chat.SendMessage;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Infrastructure.Extensions.Registration;

internal static class ChatUseCases
{
    /// <summary>
    /// Añadir casos de uso Chat
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddChatUseCases(this IServiceCollection services)
    {
        //Registro de casos de uso de chat - Streaming
        services.AddScoped<ChatStreamHandler>();

        return services;
    }
}
