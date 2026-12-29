using Agent.Engine.Application.Ports;
using Agent.Engine.Infrastructure.Extensions.Options;
using Agent.Engine.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Agent.Engine.Infrastructure.Extensions;

public static class AuthExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {

        //Agregar JWT Generator como Singleton
        services.AddSingleton<IJwtTokenFactory, JwtTokenGenerator>();

        //Options - Nivel App
        services
            .AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateOnStart();

        //Options - Nivel Kernel
        var jwtOptions = configuration.
            GetSection(JwtOptions.SectionName).
            Get<JwtOptions>() ?? throw new InvalidOperationException(
                $"No se pudo cargar la configuración de {JwtOptions.SectionName}."
            );

        //Configuracion Auth
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();

        return services;
    }
}
