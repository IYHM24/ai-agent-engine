using Agent.Engine.Application.UseCases.Users;
using Agent.Engine.Application.UseCases.Users.Handlers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Infrastructure.Extensions.Registration;

internal static class AuthUsesCases
{
    /// <summary>
    /// Añadir casos de uso Usuarios
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddAuthUseCases(this IServiceCollection services)
    {
        //Registro de Handlers de casos de uso de Usuarios
        services.AddScoped<UserHandlers>();


        return services;
    }
}
